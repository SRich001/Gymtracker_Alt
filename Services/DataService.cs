using GymTracker.Models;
using Supabase;

namespace GymTracker.Services
{
    public class DataService : IDataService
    {

        private readonly Client _supabaseClient;

        public DataService(Supabase.Client supabaseClient)
        {
            _supabaseClient = supabaseClient;
        }

        public async Task<IEnumerable<Exercise>> GetExercises()
        {
            var response = await _supabaseClient.From<Exercise>().Get();
            return response.Models.OrderByDescending(b => b.CreatedAt);
        }

        public async Task CreateExercise(Exercise exercise)
        {
            await _supabaseClient.From<Exercise>().Insert(exercise);
        }

        public async Task DeleteExercise(int id)
        {
            await _supabaseClient.From<Exercise>()
                .Where(b => b.Id == id).Delete();
        }


        public async Task UpdateExercise(Exercise exercise)
        {
            await _supabaseClient.From<Exercise>().Where(b => b.Id == exercise.Id)
                .Set(b => b.Name, exercise.Name)
                .Set(b => b.Desc, exercise.Desc)
                .Set(b => b.Sets, exercise.Sets)
                .Set(b => b.Reps, exercise.Reps)
                .Update();
        }
    }
}
