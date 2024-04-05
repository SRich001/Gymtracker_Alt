using GymTracker.ViewModels;

namespace GymTracker.Views;

public partial class GuidePage : ContentPage
{
	public GuidePage(GuideViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}