
using GymTracker.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Supabase;



namespace GymTracker.ViewModels
{
    public partial class RegisterViewModel : ObservableObject
    {

        public RegisterViewModel(Client client)
        {
            _client = client;

        }

        [ObservableProperty]

        public string _email;

        [ObservableProperty]

        public string _password;



        

        private Client _client;

        [RelayCommand]
        async Task createUser()
        {           
            await _client.Auth.SignUp(_email, _password);           
            await Shell.Current.GoToAsync("//LoginPage");            
        }

        [RelayCommand]
        async Task Cancel()
        {
            
            await Shell.Current.GoToAsync("..");
        }


    }
}
