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
using GymTracker.Services;

namespace GymTracker.ViewModels


{
   
    public partial class EntryViewModel : ObservableObject
    {
        private readonly IDataService _dataService;

        [ObservableProperty]
        private string _exerciseName;
        [ObservableProperty]
        private string _exerciseDesc;
        [ObservableProperty]
        private double _exerciseSets;
        [ObservableProperty]
        private double _exerciseReps;

        public EntryViewModel(IDataService dataService)
        {
            _dataService = dataService;
        }

        [RelayCommand]
        private async Task Save()
        {
            Exercise exercise = new()
            {
                Name = ExerciseName,
                Desc = ExerciseDesc,
                Sets = ExerciseSets,
                Reps = ExerciseReps

            };
            await _dataService.CreateExercise(exercise);

            await Shell.Current.GoToAsync("BackHome");
            await Shell.Current.DisplayAlert("Exercise created", "Check it out!", "Sounds good!");

        }





        //[ObservableProperty]

        //string text;

        //[ObservableProperty]

        //string text2;


        //[ObservableProperty]

        //public double sets;

        //[ObservableProperty]

        //public double reps;



        //[ObservableProperty]

        //double repValue;

        [ObservableProperty]

        string empty;


        [RelayCommand]

        async Task Cancel()
        {
           
            await Shell.Current.GoToAsync($"{"BackHome"}?Text={Empty}");

        }

        //[RelayCommand]
        //async Task Save()
        //{
                    
        //    await Shell.Current.GoToAsync($"{"BackHome"}?Text={Text}");

        //}


        

        

    }


}
