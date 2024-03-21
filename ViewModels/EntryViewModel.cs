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


        [ObservableProperty]

        public double sets;

        [ObservableProperty]

        public double reps;



        [ObservableProperty]

        double repValue;

        [ObservableProperty]

        string empty;


        [RelayCommand]

        async Task Cancel()
        {
           
            await Shell.Current.GoToAsync($"{"BackHome"}?Text={Empty}");

        }

        [RelayCommand]
        async Task Save()
        {
                    
            await Shell.Current.GoToAsync($"{"BackHome"}?Text={Text}");

        }


        

        

    }


}
