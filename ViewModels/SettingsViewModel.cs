
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Supabase;

using GymTracker.Views;
using GymTracker.Models;
using System.Collections.ObjectModel;
using GymTracker.Services;

namespace GymTracker.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
     
        private Client _client;

        public SettingsViewModel(Client client)
        {
            _client = client;

        }



        [RelayCommand]
        public void Lighten()
        {
            App.Current.UserAppTheme = AppTheme.Light;
        }


        [RelayCommand]
        public void Darken()
        {
            App.Current.UserAppTheme = AppTheme.Dark;

        }

        [RelayCommand]
        async Task Logout()
        {
            await _client.Auth.SignOut();
            await Shell.Current.GoToAsync(nameof(LoginPage));

        }
    }
}
