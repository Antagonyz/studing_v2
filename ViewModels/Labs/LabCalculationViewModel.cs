using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using studing.Model.Labs;
using studing.Services;
using System.Collections.ObjectModel;
using System.Globalization;

namespace studing.ViewModels.Labs;

[QueryProperty(nameof(UserId), "UserId")]
[QueryProperty(nameof(LabNumber), "LabNumber")]
[QueryProperty(nameof(StepKey), "StepKey")]
public partial class LabCalculationViewModel : ObservableObject
{
    private readonly ILabSessionService _sessionService;
    private readonly ILogger<LabCalculationViewModel> _logger;

    [ObservableProperty] private int userId;
    [ObservableProperty] private int labNumber;
    [ObservableProperty] private string stepKey = "";
    [ObservableProperty] private string title = "Вычисления";

    public ObservableCollection<CalculationField> Fields { get; } = new();

    private const double TolerancePercent = 0.15;
    private const double AbsoluteTolerance = 0.2;

    public LabCalculationViewModel(
        ILabSessionService sessionService,
        ILogger<LabCalculationViewModel> logger)
    {
        _sessionService = sessionService;
        _logger = logger;
        _logger.LogInformation("Создан LabCalculationViewModel");
    }

    partial void OnStepKeyChanged(string value) => LoadFields();
    partial void OnLabNumberChanged(int value) => LoadFields();
    partial void OnUserIdChanged(int value) => LoadFields();
    private void LoadFields()
    {
        Fields.Clear();
        _logger.LogInformation("Загрузка полей вычислений UserId={UserId} Lab={LabNumber} StepKey={StepKey}",
            UserId, LabNumber, StepKey);

        switch (LabNumber)
        {
            case 1:
                LoadLab1Fields();
                break;
            case 2:
                LoadLab2Fields();
                break;
            case 3:
                LoadLab3Fields();
                break;
            case 4:
                LoadLab4Fields();
                break;
        }
    }

    private void LoadLab1Fields()
    {
        var session = _sessionService.Get<Lab1Data>(UserId, 1);
        if (session?.SourceData == null) return;

        if (StepKey == "series")
        {
            Title = "ЛР1 — Схема 1 — Вычисления";
            var d = session.SourceData.Series;

            AddField(session, "R1", "R1 = U1 / I", d.R1);
            AddField(session, "R2", "R2 = U2 / I", d.R2);
            AddField(session, "Rvx1", "Rвх = E / I", d.RvxBySource);
            AddField(session, "Rvx2", "Rвх = R1 + R2", d.RvxBySum);
            AddField(session, "Uvx", "Uвх = U1 + U2", d.Uvx);
            AddField(session, "P1", "P1 = R1·I²", d.P1);
            AddField(session, "P2", "P2 = R2·I²", d.P2);
            AddField(session, "Ppotr", "Pпотр = Rвх·I²", d.Ppotr);
            AddField(session, "Pist", "Pист = E·I", d.Pist);
        }
        else if (StepKey == "parallel")
        {
            Title = "ЛР1 — Схема 2 — Вычисления";
            var d = session.SourceData.Parallel;

            AddField(session, "R1", "R1 = E / I2", d.R1);
            AddField(session, "R2", "R2 = E / I3", d.R2);
            AddField(session, "Rvx1", "Rвх = E / I1", d.RvxBySource);
            AddField(session, "Rvx2", "Rвх = R1·R2 / (R1 + R2)", d.RvxByParallel);
            AddField(session, "I1", "I1 = I2 + I3", d.I1);
            AddField(session, "P1", "P1 = R1·I2²", d.P1);
            AddField(session, "P2", "P2 = R2·I3²", d.P2);
            AddField(session, "Ppotr", "Pпотр = Rвх·I1²", d.Ppotr);
            AddField(session, "Pist", "Pист = E·I1", d.Pist);
        }
    }

    private void LoadLab2Fields()
    {
        var session = _sessionService.Get<Lab2Data>(UserId, 2);
        if (session?.SourceData == null) return;

        string effectiveStepKey = string.IsNullOrWhiteSpace(StepKey) ? "main" : StepKey;

        Title = "ЛР2 — Вычисления";
        var d = session.SourceData;

        AddField(session, "I1", "I1 = I'1 + I''1", d.I1);
        AddField(session, "I2", "I2 = I'2 + I''2", d.I2);
        AddField(session, "I3", "I3 = I'3 + I''3", d.I3);

        AddField(session, "UR1", "UR1 = I1·R1", d.UR1);
        AddField(session, "UR2", "UR2 = I2·R2", d.UR2);
        AddField(session, "UR3", "UR3 = I3·R3", d.UR3);
    }

    private void LoadLab3Fields()
    {
        var session = _sessionService.Get<Lab3Data>(UserId, 3);
        if (session?.SourceData == null) return;

        Title = "ЛР3 — Расчёт и проверка соотношений";

        foreach (var element in session.SourceData.Elements)
        {
            string prefix = element.Name switch
            {
                "Резистор" => "res",
                "Катушка" => "ind1",
                "Катушка 2" => "ind2",
                "Конденсатор" => "cap",
                _ => Guid.NewGuid().ToString("N")
            };

            // последние 6 столбцов таблицы 3.1
            AddField(session, $"{prefix}_Z", $"{element.Name}: Z = U / I", element.Z);
            AddField(session, $"{prefix}_Rcos", $"{element.Name}: R = Z cos φ", element.RByCos);
            AddField(session, $"{prefix}_Xsin", $"{element.Name}: X = Z sin φ", element.XBySin);

            if (element.LmH > 0)
                AddField(session, $"{prefix}_L", $"{element.Name}: L", element.LmH);

            if (element.CMkF > 0)
                AddField(session, $"{prefix}_C", $"{element.Name}: C", element.CMkF);

            // Ze^jφ как модуль, чтобы было что проверять числом
            AddField(session, $"{prefix}_Ze", $"{element.Name}: |Ze^jφ|", element.Z);

            // проверка соотношений
            AddField(session, $"{prefix}_Rcheck", $"{element.Name}: R = P / I²", element.RByPower);
            AddField(session, $"{prefix}_Xcheck", $"{element.Name}: X = √(Z² − R²)", element.XBySqrt);
            AddField(session, $"{prefix}_Phicheck", $"{element.Name}: φ = arctg(X / R)", element.PhiByArctg);
        }
    }

    private void LoadLab4Fields()
    {
        var session = _sessionService.Get<Lab4Data>(UserId, 4);
        if (session?.SourceData == null) return;

        // Для ЛР4 вычисления только на второй схеме
        if (StepKey != "circuit")
        {
            Title = "ЛР4 — Вычисления";
            return;
        }

        Title = "ЛР4 — Схема 2 — Графический расчёт";
        var d = session.SourceData.Step2;

        AddField(session, "U_Graph", "U (граф. расчёт)", d.U_Graph);
        AddField(session, "U1_Graph", "U1 (граф. расчёт)", d.U1_Graph);
        AddField(session, "U2_Graph", "U2 (граф. расчёт)", d.U2_Graph);
        AddField(session, "I1_Graph", "I1 (граф. расчёт)", d.I1_Graph);
        AddField(session, "I2_Graph", "I2 (граф. расчёт)", d.I2_Graph);
        AddField(session, "I3_Graph", "I3 (граф. расчёт)", d.I3_Graph);
    }

    private LabStepState? ResolveStep<T>(LabSession<T> session)
    {
        if (session.Steps == null || session.Steps.Count == 0)
            return null;

        if (!string.IsNullOrWhiteSpace(StepKey))
        {
            var exact = session.Steps.FirstOrDefault(x => x.StepKey == StepKey);
            if (exact != null)
                return exact;
        }

        return session.Steps.FirstOrDefault();
    }

    private void AddField<T>(LabSession<T> session, string key, string label, double expected)
    {
        var step = ResolveStep(session);
        if (step == null)
            return;

        Fields.Add(new CalculationField
        {
            Key = key,
            Label = label,
            ExpectedValue = expected,
            Input = step.InputValues.TryGetValue(key, out var input) ? input : "",
            Status = step.ValidationResults.TryGetValue(key, out var status) ? status : ""
        });
    }

    [RelayCommand]
    private void ValidateField(CalculationField field)
    {
        if (field == null)
        {
            _logger.LogWarning("Проверка поля вызвана без поля UserId={UserId} Lab={LabNumber}", UserId, LabNumber);
            return;
        }

        var status = Validate(field.Input, field.ExpectedValue);
        _logger.LogInformation("Проверено поле UserId={UserId} Lab={LabNumber} StepKey={StepKey} Field={FieldKey} Input={Input} Expected={Expected} Status={Status}",
            UserId, LabNumber, StepKey, field.Key, field.Input, field.ExpectedValue, status);
        field.Status = status;

        switch (LabNumber)
        {
            case 1:
                SaveField<Lab1Data>(field, status);
                break;
            case 2:
                SaveField<Lab2Data>(field, status);
                break;
            case 3:
                SaveField<Lab3Data>(field, status);
                break;
            case 4:
                SaveField<Lab4Data>(field, status);
                break;
        }
    }

    private void SaveField<T>(CalculationField field, string status)
    {
        var session = _sessionService.Get<T>(UserId, LabNumber);
        if (session == null)
            return;

        var step = ResolveStep(session);
        if (step == null)
            return;

        step.InputValues[field.Key] = field.Input;
        step.ValidationResults[field.Key] = status;

        _sessionService.Save(session);
        _logger.LogInformation("Сохранен результат проверки UserId={UserId} Lab={LabNumber} StepKey={StepKey} Field={FieldKey} Status={Status}",
            UserId, LabNumber, StepKey, field.Key, status);
    }

    private string Validate(string input, double expected)
    {
        if (string.IsNullOrWhiteSpace(input))
            return "";

        input = input.Trim().Replace(',', '.');

        if (!double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out var value))
            return "Некорректный ввод";

        expected = Math.Round(expected, 2);
        double absError = Math.Abs(value - expected);

        bool isCorrect;
        if (Math.Abs(expected) < 1.0)
        {
            isCorrect = absError <= AbsoluteTolerance;
        }
        else
        {
            double relError = absError / Math.Abs(expected);
            isCorrect = relError <= TolerancePercent || absError <= AbsoluteTolerance;
        }

        return isCorrect ? "Верно" : "Неверно";
    }

    [RelayCommand]
    private async Task Close()
    {
        _logger.LogInformation("Закрыта страница вычислений UserId={UserId} Lab={LabNumber} StepKey={StepKey}",
            UserId, LabNumber, StepKey);
        await Shell.Current.GoToAsync("..");
    }
}