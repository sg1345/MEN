using MEN.Data.Models;
using MEN.Data.Repository.Contracts;
using Microsoft.EntityFrameworkCore;

namespace MEN.Data.Repository
{
    public class ExerciseRepository : BaseRepository, IExerciseRepository
    {
        protected ExerciseRepository(MENDbContext dbContext) : base(dbContext)
        {
        }

        public async Task AddExerciseAsync(Exercise exercise)
        {
            await DbContext.Exercises.AddAsync(exercise);
        }

        public async Task<IEnumerable<Exercise>> GetAllExercisesAsync()
        {
            return await DbContext.Exercises
                .ToArrayAsync();
        }

        public async Task<Exercise?> GetExerciseAsync(Guid id)
        {
            return await DbContext.Exercises
                .SingleOrDefaultAsync(e => e.Id == id);
        }

        public void UpdateExercise(Exercise exercise)
        {
            DbContext.Exercises.Update(exercise);
        }
    }
}
