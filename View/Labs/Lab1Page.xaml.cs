using studing.ViewModels.Labs;

namespace studing.View.Labs;

public partial class Lab1Page : ContentPage
{
    public Lab1Page(Lab1ViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}