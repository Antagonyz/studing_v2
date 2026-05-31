using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using studing.Model.Labs;
using studing.Services;
using System.Collections.ObjectModel;

namespace studing.ViewModels.Labs;

public partial class Lab4VahRowViewModel : ObservableObject
{
    [ObservableProperty] private string rowName = "";
    [ObservableProperty] private string c10 = "—";
    [ObservableProperty] private string c20 = "—";
    [ObservableProperty] private string c30 = "—";
    [ObservableProperty] private string c40 = "—";
    [ObservableProperty] private string c50 = "—";
    [ObservableProperty] private string c60 = "—";
    [ObservableProperty] private string c70 = "—";
    [ObservableProperty] private string c80 = "—";
}

public partial class Lab4Step2RowViewModel : ObservableObject
{
    [ObservableProperty] private string mode = "";
    [ObservableProperty] private string u = "—";
    [ObservableProperty] private string u1 = "—";
    [ObservableProperty] private string u2 = "—";
    [ObservableProperty] private string i1 = "—";
    [ObservableProperty] private string i2 = "—";
    [ObservableProperty] private string i3 = "—";
}

[QueryProperty(nameof(UserId), "UserId")]
public partial class Lab4ViewModel : BaseLabViewModel<Lab4Data>
{
    private readonly IVariantGenerator _variantGenerator;
    protected override int LabNumber => 4;

    [ObservableProperty] private bool isSchemeEnabled;
    [ObservableProperty] private string currentSchemeImage = "lab4_scheme1.png";

    [ObservableProperty] private bool isVahStep;
    [ObservableProperty] private bool isCircuitStep;

    public ObservableCollection<Lab4VahRowViewModel> VahTable { get; } = new();
    public ObservableCollection<Lab4Step2RowViewModel> Step2Table { get; } = new();

    public Lab4ViewModel(
        LocalDbService dbService,
        ILabSessionService sessionService,
        IVariantGenerator variantGenerator,
        ILogger<Lab4ViewModel> logger)
        : base(dbService, sessionService, logger)
    {
        _variantGenerator = variantGenerator;
    }

    partial void OnIsSchemeEnabledChanged(bool value)
    {
        Logger.LogInformation("Переключение схемы Lab=4 UserId={UserId} Enabled={Enabled}", UserId, value);
        _ = LoadStepAsync();
    }

    protected override LabSession<Lab4Data> CreateSession(int userId, int variant)
    {
        return new LabSession<Lab4Data>
        {
            UserId = userId,
            LabNumber = 4,
            Variant = variant,
            SourceData = _variantGenerator.GenerateLab4(variant),
            Steps = new List<LabStepState>
            {
                new() { StepKey = "vah", Title = "Схема 1. Статические ВАХ" },
                new() { StepKey = "circuit", Title = "Схема 2. Эксперимент и графический расчёт" }
            }
        };
    }

    protected override Task LoadStepAsync()
    {
        Logger.LogInformation("Загрузка шага Lab=4 UserId={UserId} StepIndex={StepIndex}", UserId, CurrentStepIndex);
        var session = SessionService.Get<Lab4Data>(UserId, LabNumber);
        if (session?.SourceData == null)
            return Task.CompletedTask;

        PageTitle = $"Лаб. работа №4   Вариант: {Variant}";
        StepTitle = session.Steps[CurrentStepIndex].Title;

        string stepKey = session.Steps[CurrentStepIndex].StepKey;
        IsVahStep = stepKey == "vah";
        IsCircuitStep = stepKey == "circuit";
        CurrentSchemeImage = IsVahStep ? "lab4_scheme1.png" : "lab4_scheme2.png";

        VahTable.Clear();
        Step2Table.Clear();

        if (!IsSchemeEnabled)
        {
            StatusText = "Схема выключена";
            UpdateNavigationState(session.Steps.Count);
            return Task.CompletedTask;
        }

        if (IsVahStep)
        {
            var rows = session.SourceData.VahRows;

            VahTable.Add(new Lab4VahRowViewModel
            {
                RowName = "U н.э.1",
                C10 = $"{rows[0].UNe1:F2}",
                C20 = $"{rows[1].UNe1:F2}",
                C30 = $"{rows[2].UNe1:F2}",
                C40 = $"{rows[3].UNe1:F2}",
                C50 = $"{rows[4].UNe1:F2}",
                C60 = $"{rows[5].UNe1:F2}",
                C70 = $"{rows[6].UNe1:F2}",
                C80 = $"{rows[7].UNe1:F2}",
            });

            VahTable.Add(new Lab4VahRowViewModel
            {
                RowName = "U н.э.2",
                C10 = $"{rows[0].UNe2:F2}",
                C20 = $"{rows[1].UNe2:F2}",
                C30 = $"{rows[2].UNe2:F2}",
                C40 = $"{rows[3].UNe2:F2}",
                C50 = $"{rows[4].UNe2:F2}",
                C60 = $"{rows[5].UNe2:F2}",
                C70 = $"{rows[6].UNe2:F2}",
                C80 = $"{rows[7].UNe2:F2}",
            });

            VahTable.Add(new Lab4VahRowViewModel
            {
                RowName = "UR",
                C10 = $"{rows[0].UR:F2}",
                C20 = $"{rows[1].UR:F2}",
                C30 = $"{rows[2].UR:F2}",
                C40 = $"{rows[3].UR:F2}",
                C50 = $"{rows[4].UR:F2}",
                C60 = $"{rows[5].UR:F2}",
                C70 = $"{rows[6].UR:F2}",
                C80 = $"{rows[7].UR:F2}",
            });

            StatusText = "Показана таблица 4.1";
        }
        else if (IsCircuitStep)
        {
            var d = session.SourceData.Step2;

            Step2Table.Add(new Lab4Step2RowViewModel
            {
                Mode = "Опыт",
                U = $"{d.U_Exp:F2}",
                U1 = $"{d.U1_Exp:F2}",
                U2 = $"{d.U2_Exp:F2}",
                I1 = $"{d.I1_Exp:F2}",
                I2 = $"{d.I2_Exp:F2}",
                I3 = $"{d.I3_Exp:F2}",
            });

            Step2Table.Add(new Lab4Step2RowViewModel
            {
                Mode = "Графический расчёт",
                U = $"{d.U_Graph:F2}",
                U1 = $"{d.U1_Graph:F2}",
                U2 = $"{d.U2_Graph:F2}",
                I1 = $"{d.I1_Graph:F2}",
                I2 = $"{d.I2_Graph:F2}",
                I3 = $"{d.I3_Graph:F2}",
            });

            StatusText = "Показана таблица 4.2";
        }

        UpdateNavigationState(session.Steps.Count);
        return Task.CompletedTask;
    }

    [RelayCommand]
    private async Task ShowTask()
    {
        Logger.LogInformation("Открыто задание Lab=4 UserId={UserId}", UserId);
        await Shell.Current.DisplayAlert(
            "Задание",
            "ЛР4: нелинейная цепь постоянного тока.",
            "OK");
    }

    [RelayCommand]
    private async Task ShowCalculations()
    {
        Logger.LogInformation("Открытие страницы вычислений Lab=4 UserId={UserId} StepIndex={StepIndex}", UserId, CurrentStepIndex);
        // Вычисления только для второй схемы
        if (!IsCircuitStep)
        {
            await Shell.Current.DisplayAlert(
                "Вычисления",
                "Для первой схемы вводятся данные таблицы 4.1. Вычисления доступны только для схемы 2.",
                "OK");
            return;
        }

        await Shell.Current.GoToAsync(nameof(View.Labs.LabCalculationPage), new Dictionary<string, object>
        {
            ["UserId"] = UserId,
            ["LabNumber"] = LabNumber,
            ["StepKey"] = "circuit"
        });
    }
}