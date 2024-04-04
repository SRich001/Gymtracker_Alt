using CommunityToolkit.Mvvm.ComponentModel;
using Supabase;
using CommunityToolkit.Mvvm.Input;
using GymTracker.Views;
using Microsoft.Maui.ApplicationModel.Communication;

namespace GymTracker.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        public LoginViewModel(Client client)
        {
            _client = client;
        }

        private Client _client;

        [ObservableProperty]

        private string _email;

        [ObservableProperty]

        private string _password;
        
        
        
        [RelayCommand]

        async Task goRegister()
        {
            await Shell.Current.GoToAsync(nameof(RegisterPage));


        }

        
        
        [RelayCommand]
        async Task signIn()
        {
            await _client.Auth.SignIn(_email, _password);
            await Shell.Current.GoToAsync("//HomePage");
        }


    }


   
}
