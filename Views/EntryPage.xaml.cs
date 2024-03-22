using GymTracker.ViewModels;

namespace GymTracker.Views;

public partial class EntryPage : ContentPage
{
	public EntryPage(EntryViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;

	}

}

 