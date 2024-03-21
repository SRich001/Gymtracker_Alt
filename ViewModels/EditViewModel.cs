using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;



namespace GymTracker.ViewModels
{
    [QueryProperty(nameof(Text), nameof(Text))]
    public partial class EditViewModel : ObservableObject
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
