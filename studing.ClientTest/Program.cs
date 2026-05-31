using System.Net.Http.Json;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

Console.OutputEncoding = Encoding.UTF8;

string baseUrl = args.Length > 0 ? args[0].TrimEnd('/') : "http://localhost:5169";
using var http = new HttpClient
{
    BaseAddress = new Uri(baseUrl + "/")
};

var jsonOptions = new JsonSerializerOptions
{
    WriteIndented = true,
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
};

Console.WriteLine($"Studing local client test. Server: {baseUrl}");
Console.WriteLine();

try
{
    var home = await http.GetStringAsync("");
    Console.WriteLine("==== SERVER HOME ====");
    Console.WriteLine(home);
    Console.WriteLine();

    var ping = await http.GetFromJsonAsync<PingResponse>("api/ping");
    Print("PING", ping);

    var loginResponse = await http.PostAsJsonAsync("api/users/login", new LoginRequest("admin", "123"));
    Console.WriteLine($"LOGIN STATUS: {(int)loginResponse.StatusCode} {loginResponse.StatusCode}");

    if (loginResponse.IsSuccessStatusCode)
    {
        var user = await loginResponse.Content.ReadFromJsonAsync<UserDto>();
        Print("LOGIN USER", user);
    }

    var users = await http.GetFromJsonAsync<List<UserDto>>("api/users");
    Print("USERS", users);

    var lab1 = await http.GetFromJsonAsync<object>("api/labs/1/variant/1");
    Print("LAB 1 VARIANT 1", lab1);

    var resultResponse = await http.PostAsJsonAsync("api/lab-results", new LabResultRequest(
        UserId: 1,
        LabNumber: 1,
        StepKey: "series",
        FieldKey: "R1",
        Input: "10",
        Status: "Тестовый результат от консольного клиента"));

    Console.WriteLine($"POST LAB RESULT STATUS: {(int)resultResponse.StatusCode} {resultResponse.StatusCode}");

    var results = await http.GetFromJsonAsync<List<LabResultDto>>("api/lab-results?userId=1&labNumber=1");
    Print("LAB RESULTS", results);

    var logs = await http.GetFromJsonAsync<string[]>("api/logs/recent?lines=20");
    Print("RECENT API LOGS", logs);
}
catch (HttpRequestException ex)
{
    Console.WriteLine("Не удалось подключиться к серверу.");
    Console.WriteLine("Сначала запусти сервер командой:");
    Console.WriteLine("dotnet run --project studing.Api/studing.Api.csproj");
    Console.WriteLine();
    Console.WriteLine("Если сервер запущен на другом компьютере в локальной сети:");
    Console.WriteLine("dotnet run --project studing.ClientTest/studing.ClientTest.csproj -- http://192.168.1.20:5169");
    Console.WriteLine();
    Console.WriteLine(ex.Message);
}

void Print<T>(string title, T value)
{
    Console.WriteLine($"==== {title} ====");
    Console.WriteLine(JsonSerializer.Serialize(value, jsonOptions));
    Console.WriteLine();
}

public sealed record PingResponse(string Status, string Application, DateTimeOffset ServerTime);
public sealed record LoginRequest(string Username, string Password);
public sealed record UserDto(int Id, string Username, string Role, int Variant, string AvailableTasks);
public sealed record LabResultRequest(int UserId, int LabNumber, string StepKey, string FieldKey, string Input, string Status);
public sealed record LabResultDto(int Id, int UserId, int LabNumber, string StepKey, string FieldKey, string Input, string Status, DateTimeOffset CreatedAt);
