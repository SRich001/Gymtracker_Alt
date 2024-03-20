using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using GymTracker.Views;
using GymTracker.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymTracker.ViewModels


{


    
    public partial class EntryViewModel : ObservableObject
    {
        [ObservableProperty]

        string text;

        [ObservableProperty]

        string text2;

        
        [RelayCommand]

        async Task Cancel()
        {
            await Shell.Current.GoToAsync("..");

        }

        [RelayCommand]
        async Task Save()
        {
            MessagingCenter.Send<EntryViewModel>(this, "Hi");
            //WeakReferenceMessenger.Default.Send(new Message("Hi"));
            await Shell.Current.GoToAsync($"{"BackHome"}?Text={Text}");

        }

        





    }


}
