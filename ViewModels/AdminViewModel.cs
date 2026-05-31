using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using System.Collections.ObjectModel;
using studing.Model;
using studing.Services;

namespace studing.ViewModels;

public partial class AdminViewModel : ObservableObject
{
    private readonly LocalDbService _dbService;
    private readonly ILogger<AdminViewModel> _logger;

    public ObservableCollection<User> Users { get; } = new();

    public AdminViewModel(LocalDbService dbService, ILogger<AdminViewModel> logger)
    {
        _dbService = dbService;
        _logger = logger;
        _logger.LogInformation("Создан AdminViewModel");
        _ = LoadUsers();
    }

    [RelayCommand]
    public async Task LoadUsers()
    {
        try
        {
            var allUsers = await _dbService.GetUsersAsync();
            Users.Clear();

            foreach (var user in allUsers)
                Users.Add(user);

            _logger.LogInformation("Список пользователей загружен Count={Count}", Users.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка загрузки пользователей в админке");
            await Shell.Current.DisplayAlert("Ошибка", "Не удалось загрузить пользователей. Подробности записаны в лог.", "OK");
        }
    }

    [RelayCommand]
    private async Task AddUser()
    {
        try
        {
            string login = await Shell.Current.DisplayPromptAsync("Новый студент", "Введите логин:");
            if (string.IsNullOrWhiteSpace(login))
            {
                _logger.LogInformation("Добавление пользователя отменено: пустой логин");
                return;
            }

            string password = await Shell.Current.DisplayPromptAsync("Новый студент", "Введите пароль:");
            if (string.IsNullOrWhiteSpace(password))
            {
                _logger.LogInformation("Добавление пользователя отменено: пустой пароль Username={Username}", login);
                return;
            }

            string variantStr = await Shell.Current.DisplayPromptAsync(
                "Новый студент",
                "Номер варианта:",
                initialValue: "1",
                keyboard: Keyboard.Numeric);

            int.TryParse(variantStr, out int variant);

            string tasks = await Shell.Current.DisplayPromptAsync(
                "Новый студент",
                "Доступные задания (от 1 до 7, через запятую):",
                initialValue: "1,2,3");

            var newUser = new User
            {
                Username = login,
                Password = password,
                Role = "Student",
                Variant = variant,
                AvailableTasks = tasks ?? ""
            };

            await _dbService.AddUserAsync(newUser);
            _logger.LogInformation("Пользователь добавлен через админку UserId={UserId} Username={Username}",
                newUser.Id, newUser.Username);

            await LoadUsers();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка добавления пользователя через админку");
            await Shell.Current.DisplayAlert("Ошибка", "Не удалось добавить пользователя. Подробности записаны в лог.", "OK");
        }
    }

    [RelayCommand]
    private async Task EditUser(User user)
    {
        if (user == null)
        {
            _logger.LogWarning("EditUser вызван без пользователя");
            return;
        }

        try
        {
            string action = await Shell.Current.DisplayActionSheet(
                $"Редактировать {user.Username}",
                "Отмена",
                null,
                "Изменить вариант",
                "Изменить задания",
                "Удалить пользователя");

            _logger.LogInformation("Редактирование пользователя UserId={UserId} Action={Action}", user.Id, action);

            if (action == "Изменить вариант")
            {
                string result = await Shell.Current.DisplayPromptAsync(
                    "Вариант",
                    "Введите новый вариант:",
                    initialValue: user.Variant.ToString(),
                    keyboard: Keyboard.Numeric);

                if (int.TryParse(result, out int newVariant))
                {
                    user.Variant = newVariant;
                    await _dbService.UpdateUserAsync(user);
                    await LoadUsers();
                }
            }
            else if (action == "Изменить задания")
            {
                string result = await Shell.Current.DisplayPromptAsync(
                    "Задания",
                    "Номера заданий через запятую (например: 1,4,7):",
                    initialValue: user.AvailableTasks);

                if (result != null)
                {
                    user.AvailableTasks = result;
                    await _dbService.UpdateUserAsync(user);
                    await LoadUsers();
                }
            }
            else if (action == "Удалить пользователя")
            {
                bool confirm = await Shell.Current.DisplayAlert(
                    "Удаление",
                    $"Точно удалить {user.Username}?",
                    "Да",
                    "Нет");

                if (confirm)
                {
                    await _dbService.DeleteUserAsync(user);
                    await LoadUsers();
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка редактирования пользователя UserId={UserId}", user.Id);
            await Shell.Current.DisplayAlert("Ошибка", "Не удалось изменить пользователя. Подробности записаны в лог.", "OK");
        }
    }
}
