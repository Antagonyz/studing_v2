using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using System.Collections.ObjectModel;
using studing.Model;
using studing.Services;

namespace studing.ViewModels;

[QueryProperty(nameof(UserId), "UserId")]
public partial class StudentViewModel : ObservableObject
{
    private readonly LocalDbService _dbService;
    private readonly ILogger<StudentViewModel> _logger;

    [ObservableProperty] private int userId;
    [ObservableProperty] private User? currentUser;
    [ObservableProperty] private string selectedLab = "";

    public ObservableCollection<string> AvailableLabs { get; } = new();

    public StudentViewModel(LocalDbService dbService, ILogger<StudentViewModel> logger)
    {
        _dbService = dbService;
        _logger = logger;
        _logger.LogInformation("Создан StudentViewModel");
    }

    partial void OnUserIdChanged(int value)
    {
        _logger.LogInformation("Изменен UserId в StudentViewModel UserId={UserId}", value);
        _ = LoadStudentData();
    }

    private async Task LoadStudentData()
    {
        try
        {
            var user = await _dbService.GetUserByIdAsync(UserId);

            if (user != null)
            {
                CurrentUser = user;
                _logger.LogInformation("Загружены данные студента UserId={UserId} Username={Username} Tasks={Tasks}",
                    user.Id, user.Username, user.AvailableTasks);

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    AvailableLabs.Clear();

                    if (!string.IsNullOrWhiteSpace(user.AvailableTasks))
                    {
                        var labs = user.AvailableTasks.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                        foreach (var lab in labs)
                            AvailableLabs.Add($"Лабораторная работа №{lab.Trim()}");
                    }

                    _logger.LogInformation("Список доступных лабораторных обновлен UserId={UserId} Count={Count}",
                        UserId, AvailableLabs.Count);
                });
            }
            else
            {
                _logger.LogWarning("Студент не найден UserId={UserId}", UserId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка загрузки данных студента UserId={UserId}", UserId);
            await Shell.Current.DisplayAlert("Ошибка", "Не удалось загрузить данные студента. Подробности записаны в лог.", "OK");
        }
    }

    [RelayCommand]
    private async Task StartLab()
    {
        if (string.IsNullOrEmpty(SelectedLab))
        {
            _logger.LogWarning("Попытка запуска лабораторной без выбора UserId={UserId}", UserId);
            await Shell.Current.DisplayAlert("Внимание", "Сначала выберите работу из списка", "OK");
            return;
        }

        try
        {
            _logger.LogInformation("Запуск лабораторной UserId={UserId} SelectedLab={SelectedLab}", UserId, SelectedLab);

            switch (SelectedLab)
            {
                case "Лабораторная работа №1":
                    await Shell.Current.GoToAsync($"///Lab1Page?UserId={UserId}");
                    break;
                case "Лабораторная работа №2":
                    await Shell.Current.GoToAsync($"///Lab2Page?UserId={UserId}");
                    break;
                case "Лабораторная работа №3":
                    await Shell.Current.GoToAsync($"///Lab3Page?UserId={UserId}");
                    break;
                case "Лабораторная работа №4":
                    await Shell.Current.GoToAsync($"///Lab4Page?UserId={UserId}");
                    break;
                default:
                    _logger.LogWarning("Лабораторная не распознана UserId={UserId} SelectedLab={SelectedLab}", UserId, SelectedLab);
                    await Shell.Current.DisplayAlert("Ошибка", "Выбранная лабораторная работа не распознана", "OK");
                    break;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка запуска лабораторной UserId={UserId} SelectedLab={SelectedLab}", UserId, SelectedLab);
            await Shell.Current.DisplayAlert("Ошибка", "Не удалось открыть лабораторную. Подробности записаны в лог.", "OK");
        }
    }
}
