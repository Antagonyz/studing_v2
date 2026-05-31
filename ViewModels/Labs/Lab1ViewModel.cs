using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using studing.Model.Labs;
using studing.Services;

namespace studing.ViewModels.Labs;

[QueryProperty(nameof(UserId), "UserId")]
public partial class Lab1ViewModel : BaseLabViewModel<Lab1Data>
{
    private readonly IVariantGenerator _variantGenerator;
    protected override int LabNumber => 1;

    [ObservableProperty] private bool isSchemeEnabled;
    [ObservableProperty] private string currentSchemeImage = "lab1_scheme1.png";

    // для шага 1
    [ObservableProperty] private string eValue = "—";
    [ObservableProperty] private string r1Value = "—";
    [ObservableProperty] private string r2Value = "—";
    [ObservableProperty] private string iValue = "—";
    [ObservableProperty] private string u1Value = "—";
    [ObservableProperty] private string u2Value = "—";

    // для шага 2
    [ObservableProperty] private string i1Value = "—";
    [ObservableProperty] private string i2Value = "—";
    [ObservableProperty] private string i3Value = "—";

    public Lab1ViewModel(
        LocalDbService dbService,
        ILabSessionService sessionService,
        IVariantGenerator variantGenerator,
        ILogger<Lab1ViewModel> logger)
        : base(dbService, sessionService, logger)
    {
        _variantGenerator = variantGenerator;
    }

    partial void OnIsSchemeEnabledChanged(bool value)
    {
        Logger.LogInformation("Переключение схемы Lab=1 UserId={UserId} Enabled={Enabled}", UserId, value);
        _ = LoadStepAsync();
    }

    protected override LabSession<Lab1Data> CreateSession(int userId, int variant)
    {
        return new LabSession<Lab1Data>
        {
            UserId = userId,
            LabNumber = 1,
            Variant = variant,
            SourceData = _variantGenerator.GenerateLab1(variant),
            Steps = new List<LabStepState>
            {
                new() { StepKey = "series", Title = "Схема 1. Последовательное соединение" },
                new() { StepKey = "parallel", Title = "Схема 2. Параллельное соединение" }
            }
        };
    }

    protected override Task LoadStepAsync()
    {
        Logger.LogInformation("Загрузка шага Lab=1 UserId={UserId} StepIndex={StepIndex}", UserId, CurrentStepIndex);
        var session = SessionService.Get<Lab1Data>(UserId, LabNumber);
        if (session?.SourceData == null)
            return Task.CompletedTask;

        PageTitle = $"Лаб. работа №1   Вариант: {Variant}";
        StepTitle = session.Steps[CurrentStepIndex].Title;

        var currentStep = session.Steps[CurrentStepIndex];
        CurrentSchemeImage = currentStep.StepKey == "series"
            ? "lab1_scheme1.png"
            : "lab1_scheme2.png";

        if (!IsSchemeEnabled)
        {
            ResetValues();
            StatusText = "Схема выключена";
            UpdateNavigationState(session.Steps.Count);
            return Task.CompletedTask;
        }

        if (currentStep.StepKey == "series")
        {
            var d = session.SourceData.Series;

            EValue = $"{d.E:F2} В";
            R1Value = $"{d.R1:F2} Ом";
            R2Value = $"{d.R2:F2} Ом";
            IValue = $"{d.I:F2} A";
            U1Value = $"{d.U1:F2} В";
            U2Value = $"{d.U2:F2} В";

            I1Value = "—";
            I2Value = "—";
            I3Value = "—";

            StatusText = "Показаны данные таблицы 1.1";
        }
        else
        {
            var d = session.SourceData.Parallel;

            EValue = $"{d.E:F2} В";
            R1Value = $"{d.R1:F2} Ом";
            R2Value = $"{d.R2:F2} Ом";
            I1Value = $"{d.I1:F2} A";
            I2Value = $"{d.I2:F2} A";
            I3Value = $"{d.I3:F2} A";
            U1Value = $"{d.U1:F2} В";
            U2Value = $"{d.U2:F2} В";

            IValue = "—";

            StatusText = "Показаны данные таблицы 1.2";
        }

        UpdateNavigationState(session.Steps.Count);
        return Task.CompletedTask;
    }

    private void ResetValues()
    {
        EValue = "—";
        R1Value = "—";
        R2Value = "—";
        IValue = "—";
        I1Value = "—";
        I2Value = "—";
        I3Value = "—";
        U1Value = "—";
        U2Value = "—";
    }

    [RelayCommand]
    private async Task ShowTask()
    {
        Logger.LogInformation("Открыто задание Lab=1 UserId={UserId}", UserId);
        await Shell.Current.DisplayAlert(
            "Задание",
            "ЛР1: базовые законы расчета электрических цепей.",
            "OK");
    }

    [RelayCommand]
    private async Task ShowCalculations()
    {
        Logger.LogInformation("Открытие страницы вычислений Lab=1 UserId={UserId} StepIndex={StepIndex}", UserId, CurrentStepIndex);
        var session = SessionService.Get<Lab1Data>(UserId, LabNumber);
        if (session == null) return;

        await Shell.Current.GoToAsync(nameof(View.Labs.LabCalculationPage), new Dictionary<string, object>
        {
            ["UserId"] = UserId,
            ["LabNumber"] = LabNumber,
            ["StepKey"] = session.Steps[CurrentStepIndex].StepKey
        });
    }
}