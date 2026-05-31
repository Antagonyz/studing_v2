using studing.ViewModels.Labs;

namespace studing.View.Labs;

public partial class Lab2Page : ContentPage
{
    public Lab2Page(Lab2ViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}