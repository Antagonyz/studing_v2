using CommunityToolkit.Mvvm.ComponentModel;

namespace studing.Model.Labs
{
    public partial class CalculationField : ObservableObject
    {
        [ObservableProperty]
        private string key = "";

        [ObservableProperty]
        private string label = "";

        [ObservableProperty]
        private string input = "";

        [ObservableProperty]
        private string status = "";

        [ObservableProperty]
        private double expectedValue;
    }
}