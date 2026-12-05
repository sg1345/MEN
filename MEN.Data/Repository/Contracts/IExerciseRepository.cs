using MEN.Data.Models;

namespace MEN.Data.Repository.Contracts
{
    public interface IExerciseRepository
    {
        Task<IEnumerable<Exercise>> GetAllExercisesAsync();
        Task<Exercise?> GetExerciseAsync(Guid id);
        Task<int> SaveChangesAsync();
        Task AddExerciseAsync(Exercise exercise);
        void UpdateExercise(Exercise exercise); 
        /*
         * soft delete. meaning we will use 
         * update to set the IsDeleted property 
         * to true instead of actually deleting 
         * the record from the database.
        */
    }
}
