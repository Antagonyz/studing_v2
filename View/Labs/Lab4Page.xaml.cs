using studing.ViewModels.Labs;

namespace studing.View.Labs;

public partial class Lab4Page : ContentPage
{
    public Lab4Page(Lab4ViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}