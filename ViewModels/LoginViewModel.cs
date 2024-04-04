using CommunityToolkit.Mvvm.ComponentModel;
using Supabase;
using CommunityToolkit.Mvvm.Input;
using GymTracker.Views;

namespace GymTracker.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        [RelayCommand]

        async Task goRegister()
        {
            await Shell.Current.GoToAsync(nameof(RegisterPage));
        }
    }


   
}
