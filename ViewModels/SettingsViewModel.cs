
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GymTracker.Views;
using GymTracker.Models;
using System.Collections.ObjectModel;
using GymTracker.Services;

namespace GymTracker.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {

        public SettingsViewModel()
        {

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
    }
}
