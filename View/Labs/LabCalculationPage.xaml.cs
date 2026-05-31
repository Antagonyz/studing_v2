using Microsoft.Extensions.Logging;
using studing.ViewModels.Labs;

namespace studing.View.Labs;

public partial class LabCalculationPage : ContentPage
{
    private readonly LabCalculationViewModel _vm;
    private readonly ILogger<LabCalculationPage> _logger;

    public LabCalculationPage(LabCalculationViewModel vm, ILogger<LabCalculationPage> logger)
    {
        InitializeComponent();
        _vm = vm;
        _logger = logger;
        BindingContext = vm;
        _logger.LogInformation("Открыта страница вычислений");
    }

    private void OnValidateAllClicked(object sender, EventArgs e)
    {
        _logger.LogInformation("Запущена массовая проверка полей Count={Count}", _vm.Fields.Count);

        foreach (var field in _vm.Fields)
            _vm.ValidateFieldCommand.Execute(field);
    }
}
