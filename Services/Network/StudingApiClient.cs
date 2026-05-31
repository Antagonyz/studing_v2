using System.Net.Http.Json;
using Microsoft.Extensions.Logging;

namespace studing.Services.Network;

public sealed class StudingApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<StudingApiClient> _logger;

    public bool LastServerAvailable { get; private set; }

    public StudingApiClient(StudingApiOptions options, ILogger<StudingApiClient> logger)
    {
        _logger = logger;
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/"),
            Timeout = TimeSpan.FromSeconds(5)
        };

        _logger.LogInformation("HTTP-клиент API создан BaseUrl={BaseUrl}", _httpClient.BaseAddress);
    }

    public async Task<ApiPingResponse?> PingAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("HTTP GET api/ping");
            var ping = await _httpClient.GetFromJsonAsync<ApiPingResponse>("api/ping", cancellationToken);
            LastServerAvailable = ping != null;
            return ping;
        }
        catch (Exception ex)
        {
            LastServerAvailable = false;
            _logger.LogError(ex, "Ошибка запроса Ping к API");
            return null;
        }
    }

    public async Task<ApiUserDto?> LoginAsync(
        string username,
        string password,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("HTTP POST api/users/login Username={Username}", username);

            var response = await _httpClient.PostAsJsonAsync(
                "api/users/login",
                new ApiLoginRequest(username, password),
                cancellationToken);

            LastServerAvailable = true;

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("API вернул неуспешный статус при входе Username={Username} StatusCode={StatusCode}",
                    username, response.StatusCode);
                return null;
            }

            return await response.Content.ReadFromJsonAsync<ApiUserDto>(cancellationToken: cancellationToken);
        }
        catch (Exception ex)
        {
            LastServerAvailable = false;
            _logger.LogError(ex, "Ошибка HTTP-авторизации Username={Username}", username);
            return null;
        }
    }

    public async Task<List<ApiUserDto>> GetUsersAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("HTTP GET api/users");
            var users = await _httpClient.GetFromJsonAsync<List<ApiUserDto>>("api/users", cancellationToken);
            LastServerAvailable = true;
            return users ?? new List<ApiUserDto>();
        }
        catch (Exception ex)
        {
            LastServerAvailable = false;
            _logger.LogError(ex, "Ошибка получения пользователей через API");
            return new List<ApiUserDto>();
        }
    }

    public async Task<TLabData?> GetLabVariantAsync<TLabData>(
        int labNumber,
        int variant,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("HTTP GET api/labs/{LabNumber}/variant/{Variant}", labNumber, variant);
            var data = await _httpClient.GetFromJsonAsync<TLabData>(
                $"api/labs/{labNumber}/variant/{variant}",
                cancellationToken);
            LastServerAvailable = true;
            return data;
        }
        catch (Exception ex)
        {
            LastServerAvailable = false;
            _logger.LogError(ex, "Ошибка получения варианта лабораторной через API Lab={LabNumber} Variant={Variant}",
                labNumber, variant);
            return default;
        }
    }

    public async Task<bool> SendLabResultAsync(
        ApiLabResultRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("HTTP POST api/lab-results UserId={UserId} Lab={LabNumber} Field={FieldKey}",
                request.UserId, request.LabNumber, request.FieldKey);

            var response = await _httpClient.PostAsJsonAsync("api/lab-results", request, cancellationToken);
            LastServerAvailable = true;

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("API не принял результат лабораторной StatusCode={StatusCode}", response.StatusCode);
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            LastServerAvailable = false;
            _logger.LogError(ex, "Ошибка отправки результата лабораторной через API");
            return false;
        }
    }
}
