using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GymTracker.Models;
using GymTracker.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;



namespace GymTracker.ViewModels
{
    [QueryProperty(nameof(Exercise), "ExerciseObject")]
    public partial class EditViewModel : ObservableObject
    {

        private readonly IDataService _dataService;

        [ObservableProperty]
        private Exercise _exercise;



        public EditViewModel(IDataService dataService)
        {
           
            _dataService = dataService;




        }





        [RelayCommand]
        async Task Cancel()
        {

            await Shell.Current.GoToAsync("BackHome");

        }

        [RelayCommand]
        async Task Save()
        {

            if (!string.IsNullOrEmpty(Exercise.Name))
            {
                await _dataService.UpdateExercise(Exercise);


                await Shell.Current.GoToAsync("BackHome");
            }

            else
            {
                await Shell.Current.DisplayAlert("Error", "No title!", "OK");
            }

        }


      







        //[ObservableProperty]

        //string empty;


        //[RelayCommand]
    }

}
