using GymTracker.ViewModels;

namespace GymTracker.Views;

public partial class LoginPage : ContentPage
{
	public LoginPage(LoginViewModel vm)
	{
		InitializeComponent();

		BindingContext = vm;
	}
}