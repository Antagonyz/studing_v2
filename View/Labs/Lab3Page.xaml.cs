using studing.ViewModels.Labs;

namespace studing.View.Labs;

public partial class Lab3Page : ContentPage
{
    public Lab3Page(Lab3ViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}