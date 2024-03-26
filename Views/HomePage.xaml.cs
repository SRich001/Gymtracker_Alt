using GymTracker.ViewModels;

namespace GymTracker.Views;

public partial class HomePage : ContentPage
{
	public HomePage(HomeViewModel vm)
	{
		InitializeComponent();
		
		BindingContext = vm;
		
	}

	
}