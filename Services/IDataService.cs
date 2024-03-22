using GymTracker.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymTracker.Services
{
    public interface IDataService
    {
        Task<IEnumerable<Exercise>> GetExercises();
        Task CreateExercise(Exercise exercise);
        Task DeleteExercise(int id);
        Task UpdateExercise(Exercise exercise);



    }
}
