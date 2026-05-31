using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using studing.Model.Labs;
using studing.Services;

namespace studing.ViewModels.Labs
{
    public abstract partial class BaseLabViewModel<TSourceData> : ObservableObject
    {
        protected readonly LocalDbService DbService;
        protected readonly ILabSessionService SessionService;
        protected readonly ILogger Logger;

        protected abstract int LabNumber { get; }

        [ObservableProperty] private int userId;
        [ObservableProperty] private int variant;
        [ObservableProperty] private int currentStepIndex;
        [ObservableProperty] private string pageTitle = "";
        [ObservableProperty] private string stepTitle = "";
        [ObservableProperty] private string statusText = "";
        [ObservableProperty] private bool canGoNext;
        [ObservableProperty] private bool canGoBack;
        [ObservableProperty] private bool canFinish;

        protected BaseLabViewModel(
            LocalDbService dbService,
            ILabSessionService sessionService,
            ILogger logger)
        {
            DbService = dbService;
            SessionService = sessionService;
            Logger = logger;
            Logger.LogInformation("Создана ViewModel лабораторной Type={Type}", GetType().Name);
        }

        partial void OnUserIdChanged(int value)
        {
            Logger.LogInformation("Изменен UserId лабораторной Lab={LabNumber} UserId={UserId}", LabNumber, value);
            _ = InitializeAsync();
        }

        protected async Task InitializeAsync()
        {
            try
            {
                Logger.LogInformation("Инициализация лабораторной Lab={LabNumber} UserId={UserId}", LabNumber, UserId);

                var user = await DbService.GetUserByIdAsync(UserId);
                if (user == null)
                {
                    StatusText = "Пользователь не найден";
                    Logger.LogWarning("Пользователь для лабораторной не найден Lab={LabNumber} UserId={UserId}", LabNumber, UserId);
                    return;
                }

                Variant = user.Variant;

                var session = SessionService.Get<TSourceData>(UserId, LabNumber);
                if (session == null)
                {
                    session = CreateSession(UserId, Variant);
                    SessionService.Save(session);
                    Logger.LogInformation("Создана новая сессия лабораторной Lab={LabNumber} UserId={UserId} Variant={Variant}",
                        LabNumber, UserId, Variant);
                }

                await LoadStepAsync();
            }
            catch (Exception ex)
            {
                StatusText = "Ошибка инициализации лабораторной";
                Logger.LogError(ex, "Ошибка инициализации лабораторной Lab={LabNumber} UserId={UserId}", LabNumber, UserId);
                await Shell.Current.DisplayAlert("Ошибка", "Не удалось открыть лабораторную. Подробности записаны в лог.", "OK");
            }
        }

        protected abstract LabSession<TSourceData> CreateSession(int userId, int variant);
        protected abstract Task LoadStepAsync();

        [RelayCommand]
        protected async Task NextStep()
        {
            try
            {
                var session = SessionService.Get<TSourceData>(UserId, LabNumber);
                if (session == null)
                {
                    Logger.LogWarning("Переход вперед невозможен: сессия не найдена Lab={LabNumber} UserId={UserId}", LabNumber, UserId);
                    return;
                }

                if (CurrentStepIndex < session.Steps.Count - 1)
                {
                    CurrentStepIndex++;
                    Logger.LogInformation("Переход на следующий шаг Lab={LabNumber} UserId={UserId} StepIndex={StepIndex}",
                        LabNumber, UserId, CurrentStepIndex);
                    await LoadStepAsync();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Ошибка перехода на следующий шаг Lab={LabNumber} UserId={UserId}", LabNumber, UserId);
                await Shell.Current.DisplayAlert("Ошибка", "Не удалось перейти к следующему шагу. Подробности записаны в лог.", "OK");
            }
        }

        [RelayCommand]
        protected async Task PreviousStep()
        {
            try
            {
                if (CurrentStepIndex > 0)
                {
                    CurrentStepIndex--;
                    Logger.LogInformation("Переход на предыдущий шаг Lab={LabNumber} UserId={UserId} StepIndex={StepIndex}",
                        LabNumber, UserId, CurrentStepIndex);
                    await LoadStepAsync();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Ошибка перехода на предыдущий шаг Lab={LabNumber} UserId={UserId}", LabNumber, UserId);
                await Shell.Current.DisplayAlert("Ошибка", "Не удалось перейти к предыдущему шагу. Подробности записаны в лог.", "OK");
            }
        }

        [RelayCommand]
        protected virtual async Task FinishLab()
        {
            try
            {
                var session = SessionService.Get<TSourceData>(UserId, LabNumber);
                if (session == null)
                {
                    Logger.LogWarning("Завершение невозможно: сессия не найдена Lab={LabNumber} UserId={UserId}", LabNumber, UserId);
                    return;
                }

                session.IsCompleted = true;
                SessionService.Save(session);

                Logger.LogInformation("Лабораторная завершена Lab={LabNumber} UserId={UserId}", LabNumber, UserId);
                await Shell.Current.DisplayAlert("Завершено", "Лабораторная работа завершена", "OK");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Ошибка завершения лабораторной Lab={LabNumber} UserId={UserId}", LabNumber, UserId);
                await Shell.Current.DisplayAlert("Ошибка", "Не удалось завершить лабораторную. Подробности записаны в лог.", "OK");
            }
        }

        protected void UpdateNavigationState(int stepsCount)
        {
            CanGoBack = CurrentStepIndex > 0;
            CanGoNext = CurrentStepIndex < stepsCount - 1;
            CanFinish = CurrentStepIndex == stepsCount - 1;

            Logger.LogInformation(
                "Обновлено состояние навигации Lab={LabNumber} UserId={UserId} StepIndex={StepIndex} StepsCount={StepsCount} Back={CanGoBack} Next={CanGoNext} Finish={CanFinish}",
                LabNumber,
                UserId,
                CurrentStepIndex,
                stepsCount,
                CanGoBack,
                CanGoNext,
                CanFinish);
        }
    }
}
