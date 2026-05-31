using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using studing.Services;
using studing.Services.Network;

namespace studing.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly LocalDbService _dbService;
    private readonly StudingApiClient _apiClient;
    private readonly ILogger<MainViewModel> _logger;

    [ObservableProperty] private string username = "";
    [ObservableProperty] private string password = "";
    [ObservableProperty] private string apiStatus = "API: проверка соединения...";

    public string MessageOne => "Введите логин:";
    public string MessageTwo => "Логин...";
    public string Message3 => "Введите пароль:";
    public string Message4 => "Пароль...";
    public string TextButton => "Войти";

    public MainViewModel(
        LocalDbService dbService,
        StudingApiClient apiClient,
        ILogger<MainViewModel> logger)
    {
        _dbService = dbService;
        _apiClient = apiClient;
        _logger = logger;
        _logger.LogInformation("Создан MainViewModel");

        _ = MonitorApiStatusAsync();
    }

    private async Task MonitorApiStatusAsync()
    {
        await CheckApiStatusAsync();

        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));
        while (await timer.WaitForNextTickAsync())
        {
            await CheckApiStatusAsync();
        }
    }

    private async Task CheckApiStatusAsync()
    {
        var ping = await _apiClient.PingAsync();

        SetApiStatus(ping == null
            ? "API: сервер не запущен, будет использована локальная база"
            : $"API: подключен ({ping.Application})");
    }

    private void SetApiStatus(string text)
    {
        MainThread.BeginInvokeOnMainThread(() => ApiStatus = text);
    }

    [RelayCommand]
    private async Task Click()
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            _logger.LogWarning("Попытка входа с пустым логином или паролем");
            await Shell.Current.DisplayAlert("Ошибка", "Заполните все поля", "OK");
            return;
        }

        try
        {
            _logger.LogInformation("Старт авторизации Username={Username}", Username);

            var apiUser = await _apiClient.LoginAsync(Username, Password);
            if (apiUser != null)
            {
                SetApiStatus("API: подключен, вход выполнен через сервер");
                _logger.LogInformation("API-авторизация успешна UserId={UserId} Username={Username} Role={Role}",
                    apiUser.Id, apiUser.Username, apiUser.Role);

                await NavigateAfterLoginAsync(apiUser.Id, apiUser.Username, apiUser.Role);
                return;
            }

            if (_apiClient.LastServerAvailable)
            {
                SetApiStatus("API: подключен, но логин или пароль не подошли");
            }
            else
            {
                SetApiStatus("API: сервер не запущен, проверяем локальную базу");
            }

            _logger.LogInformation("API-авторизация недоступна или отклонена. Пробуем локальную базу Username={Username}", Username);
            var localUser = await _dbService.LoginAsync(Username, Password);

            if (localUser != null)
            {
                _logger.LogInformation("Локальная авторизация успешна UserId={UserId} Username={Username} Role={Role}",
                    localUser.Id, localUser.Username, localUser.Role);

                await NavigateAfterLoginAsync(localUser.Id, localUser.Username, localUser.Role);
                return;
            }

            _logger.LogWarning("Авторизация отклонена Username={Username}", Username);
            await Shell.Current.DisplayAlert("Упс!", "Неверный логин или пароль", "OK");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка во время авторизации Username={Username}", Username);
            await Shell.Current.DisplayAlert("Ошибка", "Не удалось выполнить вход. Подробности записаны в лог.", "OK");
        }
    }

    private async Task NavigateAfterLoginAsync(int userId, string username, string role)
    {
        if (role == "Admin")
        {
            string action = await Shell.Current.DisplayActionSheet(
                "Выберите действие",
                "Отмена",
                null,
                "К списку лабораторных работ",
                "Admin panel");

            _logger.LogInformation("Администратор выбрал действие UserId={UserId} Username={Username} Action={Action}",
                userId, username, action);

            if (action == "Admin panel")
            {
                await Shell.Current.GoToAsync("///AdminPage");
            }
            else if (action == "К списку лабораторных работ")
            {
                await Shell.Current.GoToAsync($"///MenuPage?UserId={userId}");
            }
        }
        else
        {
            await Shell.Current.GoToAsync($"///MenuPage?UserId={userId}");
        }
    }
}
