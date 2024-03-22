using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GymTracker.Views;
using GymTracker.Models;
using System.Collections.ObjectModel;
using GymTracker.Services;

namespace GymTracker.ViewModels
{
    
    //[QueryProperty(nameof(Text), nameof(Text))]
       
    public partial class HomeViewModel : ObservableObject

    {

        private readonly IDataService _dataService;

        public ObservableCollection<Exercise> Exercises { get; set; } = new();

                       
        public HomeViewModel(IDataService dataService)
        {
            _dataService = dataService;         
        }

        [RelayCommand]
        public async Task Show()
        {
            Exercises.Clear();

            
            
                var exercises = await _dataService.GetExercises();

                if (exercises != null)
                {
                    foreach (var exercise in exercises)
                    {
                        Exercises.Add(exercise);
                    }

                }
                
            

            
            

            

        }

      
        [RelayCommand]
        private async Task Delete(Exercise exercise)
        {
            await _dataService.DeleteExercise(exercise.Id);
            await Show();

        }

        [RelayCommand]
        async Task Click()
        {
            
            await Shell.Current.GoToAsync(nameof(EntryPage));

        }


        [RelayCommand]
        private async Task Edit(Exercise exercise) => await Shell.Current.GoToAsync("EditPage", new Dictionary<string, object>
        {
            {"ExerciseObject", exercise}
        }

         );
        
            
        
        


    }
}
