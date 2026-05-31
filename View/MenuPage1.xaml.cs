using studing.ViewModels;
using Microsoft.Maui.Controls;

namespace studing.View
{
    [QueryProperty(nameof(UserId), "UserId")]
	public partial class MenuPage1 : ContentPage
	{
		// Получает параметр из Shell навигации и перенаправляет его во ViewModel
		public int UserId
		{
			set
			{
				if (BindingContext is StudentViewModel vm)
				{
					vm.UserId = value;
				}
			}
		}

		public MenuPage1(StudentViewModel vm)
		{
			InitializeComponent();
			BindingContext = vm;
		}
	}
}
