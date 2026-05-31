using System.Diagnostics;
using System.Text.Encodings.Web;
using System.Text.Json;
using studing.Api.Models;
using studing.Api.Services;
using studing.Services;
using studing.Services.Logging;

var builder = WebApplication.CreateBuilder(args);

// Сервер слушает не только localhost, но и локальную сеть.
// В браузере на этом же ПК: http://localhost:5169
// С другого устройства: http://IP_КОМПЬЮТЕРА:5169
builder.WebHost.UseUrls("http://0.0.0.0:5169");

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("LocalTesting", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Information);
builder.Logging.AddFilter("Microsoft.AspNetCore", LogLevel.Warning);
builder.Logging.AddFilter("Microsoft.Hosting.Lifetime", LogLevel.Information);
builder.Logging.AddFilter("studing.Api", LogLevel.Information);
builder.Logging.AddFilter("HttpRequests", LogLevel.Information);
builder.Logging.AddFile(options =>
{
    options.DirectoryPath = Path.Combine(builder.Environment.ContentRootPath, "logs");
    options.FileNamePrefix = "api";
    options.MinimumLevel = LogLevel.Information;
});

builder.Services.AddSingleton<JsonStudingRepository>();
builder.Services.AddSingleton<IVariantGenerator, VariantGenerator>();

var app = builder.Build();

app.UseCors("LocalTesting");

await app.Services.GetRequiredService<JsonStudingRepository>().InitializeAsync();

var requestLogger = app.Services
    .GetRequiredService<ILoggerFactory>()
    .CreateLogger("HttpRequests");

app.Use(async (context, next) =>
{
    var stopwatch = Stopwatch.StartNew();
    requestLogger.LogInformation("HTTP START {Method} {Path} RemoteIp={RemoteIp}",
        context.Request.Method,
        context.Request.Path,
        context.Connection.RemoteIpAddress);

    try
    {
        await next();
    }
    catch (Exception ex)
    {
        requestLogger.LogError(ex, "HTTP ERROR {Method} {Path}", context.Request.Method, context.Request.Path);
        throw;
    }
    finally
    {
        stopwatch.Stop();
        requestLogger.LogInformation("HTTP END {Method} {Path} Status={StatusCode} ElapsedMs={ElapsedMs}",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            stopwatch.ElapsedMilliseconds);
    }
});

app.MapGet("/", () => Results.Text(
    "studing.Api запущен. Проверка: http://localhost:5169/api/ping\n" +
    "Основные адреса: /api/users, /api/users/login, /api/labs/1/variant/1, /api/lab-results, /api/logs/recent",
    "text/plain; charset=utf-8"));

app.MapGet("/api/ping", () =>
{
    return Results.Ok(new PingResponse("ok", "studing.Api", DateTimeOffset.Now));
});

app.MapGet("/api/users", async (JsonStudingRepository repository) =>
{
    var users = await repository.GetUsersAsync();
    return Results.Ok(users);
});

app.MapPost("/api/users/login", async (LoginRequest request, JsonStudingRepository repository) =>
{
    var user = await repository.LoginAsync(request);
    return user == null ? Results.Unauthorized() : Results.Ok(user);
});

app.MapPost("/api/users", async (CreateUserRequest request, JsonStudingRepository repository) =>
{
    if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        return Results.BadRequest("Username и Password обязательны.");

    var user = await repository.CreateUserAsync(request);
    return Results.Created($"/api/users/{user.Id}", user);
});

app.MapPut("/api/users/{id:int}", async (int id, UpdateUserRequest request, JsonStudingRepository repository) =>
{
    var user = await repository.UpdateUserAsync(id, request);
    return user == null ? Results.NotFound() : Results.Ok(user);
});

app.MapDelete("/api/users/{id:int}", async (int id, JsonStudingRepository repository) =>
{
    bool deleted = await repository.DeleteUserAsync(id);
    return deleted ? Results.NoContent() : Results.NotFound();
});

app.MapGet("/api/tasks/{variantNumber:int}", async (int variantNumber, JsonStudingRepository repository) =>
{
    var tasks = await repository.GetTasksForVariantAsync(variantNumber);
    return Results.Ok(tasks);
});

app.MapGet("/api/labs/{labNumber:int}/variant/{variant:int}",
    (int labNumber, int variant, IVariantGenerator variantGenerator) =>
    {
        object data = labNumber switch
        {
            1 => variantGenerator.GenerateLab1(variant),
            2 => variantGenerator.GenerateLab2(variant),
            3 => variantGenerator.GenerateLab3(variant),
            4 => variantGenerator.GenerateLab4(variant),
            _ => new { Error = "Лабораторная должна быть от 1 до 4." }
        };

        return labNumber is >= 1 and <= 4
            ? Results.Ok(data)
            : Results.BadRequest(data);
    });

app.MapPost("/api/lab-results", async (LabResultRequest request, JsonStudingRepository repository) =>
{
    if (request.UserId <= 0 || request.LabNumber <= 0 || string.IsNullOrWhiteSpace(request.FieldKey))
        return Results.BadRequest("UserId, LabNumber и FieldKey обязательны.");

    var result = await repository.AddLabResultAsync(request);
    return Results.Created($"/api/lab-results/{result.Id}", result);
});

app.MapGet("/api/lab-results", async (int? userId, int? labNumber, JsonStudingRepository repository) =>
{
    var results = await repository.GetLabResultsAsync(userId, labNumber);
    return Results.Ok(results);
});

app.MapGet("/api/logs/recent", (int? lines, IWebHostEnvironment environment) =>
{
    int take = Math.Clamp(lines ?? 100, 1, 1000);
    string logDirectory = Path.Combine(environment.ContentRootPath, "logs");

    if (!Directory.Exists(logDirectory))
        return Results.Ok(Array.Empty<string>());

    string? lastLogFile = Directory
        .EnumerateFiles(logDirectory, "api-*.log")
        .OrderByDescending(File.GetLastWriteTimeUtc)
        .FirstOrDefault();

    if (lastLogFile == null)
        return Results.Ok(Array.Empty<string>());

    var recentLines = File.ReadLines(lastLogFile).TakeLast(take).ToArray();
    return Results.Ok(recentLines);
});

app.Run();
