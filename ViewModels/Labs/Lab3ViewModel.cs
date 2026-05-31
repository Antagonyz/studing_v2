using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using studing.Model.Labs;
using studing.Services;
using System.Collections.ObjectModel;

namespace studing.ViewModels.Labs;

public partial class Lab3RowViewModel : ObservableObject
{
    [ObservableProperty] private string element = "";
    [ObservableProperty] private string u = "";
    [ObservableProperty] private string i = "";
    [ObservableProperty] private string p = "";
    [ObservableProperty] private string phi = "";
}

[QueryProperty(nameof(UserId), "UserId")]
public partial class Lab3ViewModel : BaseLabViewModel<Lab3Data>
{
    private readonly IVariantGenerator _variantGenerator;
    protected override int LabNumber => 3;

    [ObservableProperty] private bool isSchemeEnabled;
    [ObservableProperty] private string currentSchemeImage = "lab3_scheme1.png";
    [ObservableProperty] private bool showTable;

    public ObservableCollection<Lab3RowViewModel> Rows { get; } = new();

    public Lab3ViewModel(
        LocalDbService dbService,
        ILabSessionService sessionService,
        IVariantGenerator variantGenerator,
        ILogger<Lab3ViewModel> logger)
        : base(dbService, sessionService, logger)
    {
        _variantGenerator = variantGenerator;
    }

    partial void OnIsSchemeEnabledChanged(bool value)
    {
        Logger.LogInformation("Переключение схемы Lab=3 UserId={UserId} Enabled={Enabled}", UserId, value);
        _ = LoadStepAsync();
    }

    protected override LabSession<Lab3Data> CreateSession(int userId, int variant)
    {
        return new LabSession<Lab3Data>
        {
            UserId = userId,
            LabNumber = 3,
            Variant = variant,
            SourceData = _variantGenerator.GenerateLab3(variant),
            Steps = new List<LabStepState>
            {
                new()
                {
                    StepKey = "main",
                    Title = "Схема 1. Исследование двухполюсников"
                }
            }
        };
    }

    protected override Task LoadStepAsync()
    {
        Logger.LogInformation("Загрузка шага Lab=3 UserId={UserId} StepIndex={StepIndex}", UserId, CurrentStepIndex);
        var session = SessionService.Get<Lab3Data>(UserId, LabNumber);
        if (session?.SourceData == null)
            return Task.CompletedTask;

        PageTitle = $"Лаб. работа №3   Вариант: {Variant}";
        StepTitle = session.Steps[0].Title;
        CurrentSchemeImage = "lab3_scheme1.png";

        Rows.Clear();

        if (!IsSchemeEnabled)
        {
            ShowTable = false;
            StatusText = "Схема выключена";
            UpdateNavigationState(session.Steps.Count);
            return Task.CompletedTask;
        }

        ShowTable = true;

        foreach (var e in session.SourceData.Elements)
        {
            string elementName = e.Name switch
            {
                "Резистор" => $"Резистор\nR1 = {e.R1Nominal:F0} Ом",
                "Катушка" => $"Катушка\n(L = {e.LmH:F0} мГн,\nRк = {e.Rk:F0} Ом)",
                "Катушка 2" => $"Катушка 2\n(Rк2 = {e.Rk2:F0} Ом)",
                "Конденсатор" => $"Конденсатор\nC = {e.CMkF:F0} мкФ",
                _ => e.Name
            };

            Rows.Add(new Lab3RowViewModel
            {
                Element = elementName,
                U = $"{e.U:F2}",
                I = $"{e.I:F3}",
                P = $"{e.P:F3}",
                Phi = $"{e.PhiDeg:F2}"
            });
        }

        StatusText = "Показаны опытные данные таблицы 3.1";
        UpdateNavigationState(session.Steps.Count);
        return Task.CompletedTask;
    }

    [RelayCommand]
    private async Task ShowTask()
    {
        Logger.LogInformation("Открыто задание Lab=3 UserId={UserId}", UserId);
        await Shell.Current.DisplayAlert(
            "Задание",
            "ЛР3: определение параметров R, L и C в цепях синусоидального тока.",
            "OK");
    }

    [RelayCommand]
    private async Task ShowCalculations()
    {
        Logger.LogInformation("Открытие страницы вычислений Lab=3 UserId={UserId} StepIndex={StepIndex}", UserId, CurrentStepIndex);
        await Shell.Current.GoToAsync(nameof(View.Labs.LabCalculationPage), new Dictionary<string, object>
        {
            ["UserId"] = UserId,
            ["LabNumber"] = LabNumber,
            ["StepKey"] = "main"
        });
    }
}