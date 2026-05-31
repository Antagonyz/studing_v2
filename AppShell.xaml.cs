using studing.View;
using studing.View.Labs;

namespace studing
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(LabCalculationPage), typeof(LabCalculationPage));
        }
    }
}
