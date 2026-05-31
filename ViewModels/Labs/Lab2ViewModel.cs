using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using studing.Model.Labs;
using studing.Services;

namespace studing.ViewModels.Labs;

[QueryProperty(nameof(UserId), "UserId")]
public partial class Lab2ViewModel : BaseLabViewModel<Lab2Data>
{
    private readonly IVariantGenerator _variantGenerator;
    protected override int LabNumber => 2;

    [ObservableProperty] private bool isSchemeEnabled;
    [ObservableProperty] private string currentSchemeImage = "lab2_scheme1.png";

    [ObservableProperty] private string r1Value = "—";
    [ObservableProperty] private string r2Value = "—";
    [ObservableProperty] private string r3Value = "—";

    [ObservableProperty] private string bothE1Value = "—";
    [ObservableProperty] private string bothE2Value = "—";
    [ObservableProperty] private string bothI1Value = "—";
    [ObservableProperty] private string bothUr1Value = "—";
    [ObservableProperty] private string bothI2Value = "—";
    [ObservableProperty] private string bothUr2Value = "—";
    [ObservableProperty] private string bothI3Value = "—";
    [ObservableProperty] private string bothUr3Value = "—";

    [ObservableProperty] private string e1OnlyI1Value = "—";
    [ObservableProperty] private string e1OnlyI2Value = "—";
    [ObservableProperty] private string e1OnlyI3Value = "—";

    [ObservableProperty] private string e2OnlyI1Value = "—";
    [ObservableProperty] private string e2OnlyI2Value = "—";
    [ObservableProperty] private string e2OnlyI3Value = "—";

    public Lab2ViewModel(
        LocalDbService dbService,
        ILabSessionService sessionService,
        IVariantGenerator variantGenerator,
        ILogger<Lab2ViewModel> logger)
        : base(dbService, sessionService, logger)
    {
        _variantGenerator = variantGenerator;
    }

    partial void OnIsSchemeEnabledChanged(bool value)
    {
        Logger.LogInformation("Переключение схемы Lab=2 UserId={UserId} Enabled={Enabled}", UserId, value);
        _ = LoadStepAsync();
    }

    protected override LabSession<Lab2Data> CreateSession(int userId, int variant)
    {
        return new LabSession<Lab2Data>
        {
            UserId = userId,
            LabNumber = 2,
            Variant = variant,
            SourceData = _variantGenerator.GenerateLab2(variant),
            Steps = new List<LabStepState>
            {
                new() { StepKey = "main", Title = "Схема замещения цепи" }
            }
        };
    }

    protected override Task LoadStepAsync()
    {
        Logger.LogInformation("Загрузка шага Lab=2 UserId={UserId} StepIndex={StepIndex}", UserId, CurrentStepIndex);
        var session = SessionService.Get<Lab2Data>(UserId, LabNumber);
        if (session?.SourceData == null) return Task.CompletedTask;

        PageTitle = $"Лаб. работа №2   Вариант: {Variant}";
        StepTitle = session.Steps[0].Title;

        if (!IsSchemeEnabled)
        {
            ResetValues();
            StatusText = "Схема выключена";
        }
        else
        {
            var d = session.SourceData;

            R1Value = $"{d.R1:F2} Ом";
            R2Value = $"{d.R2:F2} Ом";
            R3Value = $"{d.R3:F2} Ом";

            BothE1Value = $"{d.E1:F2} В";
            BothE2Value = $"{d.E2:F2} В";
            BothI1Value = $"{d.I1:F2} A";
            BothUr1Value = $"{d.UR1:F2} В";
            BothI2Value = $"{d.I2:F2} A";
            BothUr2Value = $"{d.UR2:F2} В";
            BothI3Value = $"{d.I3:F2} A";
            BothUr3Value = $"{d.UR3:F2} В";

            E1OnlyI1Value = $"{d.I1Prime:F2} A";
            E1OnlyI2Value = $"{d.I2Prime:F2} A";
            E1OnlyI3Value = $"{d.I3Prime:F2} A";

            E2OnlyI1Value = $"{d.I1DoublePrime:F2} A";
            E2OnlyI2Value = $"{d.I2DoublePrime:F2} A";
            E2OnlyI3Value = $"{d.I3DoublePrime:F2} A";

            StatusText = "Показаны данные для таблицы 2.1";
        }

        UpdateNavigationState(session.Steps.Count);
        return Task.CompletedTask;
    }

    private void ResetValues()
    {
        R1Value = R2Value = R3Value = "—";

        BothE1Value = BothE2Value = "—";
        BothI1Value = BothUr1Value = "—";
        BothI2Value = BothUr2Value = "—";
        BothI3Value = BothUr3Value = "—";

        E1OnlyI1Value = E1OnlyI2Value = E1OnlyI3Value = "—";
        E2OnlyI1Value = E2OnlyI2Value = E2OnlyI3Value = "—";
    }

    [RelayCommand]
    private async Task ShowTask()
    {
        Logger.LogInformation("Открыто задание Lab=2 UserId={UserId}", UserId);
        await Shell.Current.DisplayAlert("Задание", "ЛР2: законы Кирхгофа и принцип наложения.", "OK");
    }

    [RelayCommand]
    private async Task ShowCalculations()
    {
        Logger.LogInformation("Открытие страницы вычислений Lab=2 UserId={UserId} StepIndex={StepIndex}", UserId, CurrentStepIndex);
        await Shell.Current.GoToAsync(nameof(View.Labs.LabCalculationPage), new Dictionary<string, object>
        {
            ["UserId"] = UserId,
            ["LabNumber"] = LabNumber,
            ["StepKey"] = "main"
        });
    }
}