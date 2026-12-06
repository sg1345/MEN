using MEN.Data.Models;
using MEN.Data.Models.Enum;
using MEN.Data.Repository.Contracts;
using MEN.Services.Core.Contracts;
using MEN.Services.Models.Exercise;

namespace MEN.Services.Core
{
    public class ExerciseService : IExerciseService
    {
        private readonly IExerciseRepository _exerciseRepository;

        public ExerciseService(IExerciseRepository exerciseRepository)
        {
            _exerciseRepository = exerciseRepository;
        }

        public async Task AddExerciseAsync(ExerciseDto dto)
        {
            var exercise = new Exercise()
            {
                Name = dto.Name,
                Category = Enum.Parse<Category>(dto.Category),
                ExersiceType = Enum.Parse<ExersiceType>(dto.ExersiceType),
            };

            await _exerciseRepository.AddExerciseAsync(exercise);
            await EnsureSaveChangesAsync();
        }

        public async Task DeleteExerciseAsync(Guid id)
        {
            var exercise = await _exerciseRepository.GetExerciseAsync(id);
            
            if (exercise == null)
            {
                throw new Exception("Exercise not found.");
            }

            if (!exercise.IsDeleted)
            {
                exercise.IsDeleted = true;
            }

            _exerciseRepository.UpdateExercise(exercise);
            await EnsureSaveChangesAsync();


        }

        public async Task<IEnumerable<ExerciseDto>> GetAllExercisesAsync()
        {
            var exercises = await _exerciseRepository.GetAllExercisesAsync();

            if (exercises == null)
            {
                throw new Exception("No exercises found.");
            }

            return exercises
                .Where(e => !e.IsDeleted)
                .OrderBy(e => e.Name)
                .Select(e => new ExerciseDto()
                {
                    Id = e.Id,
                    Name = e.Name,
                    Category = e.Category.ToString(),
                    ExersiceType = e.ExersiceType.ToString(),
                })
                .ToList();
        }

        public async Task<ExerciseDto> GetExerciseAsync(Guid id)
        {
            var exercise = await _exerciseRepository.GetExerciseAsync(id);

            return new ExerciseDto()
            {
                Id = exercise.Id,
                Name = exercise.Name,
                Category = exercise.Category.ToString(),
                ExersiceType = exercise.ExersiceType.ToString(),
            };
            
        }

        public async Task UpdateExerciseAsync(ExerciseDto dto)
        {
            var exercise = await _exerciseRepository.GetExerciseAsync(dto.Id);

            if (exercise == null)
            {
                throw new Exception("Exercise not found.");
            }

            exercise.Name = dto.Name;
            exercise.Category = Enum.Parse<Category>(dto.Category);
            exercise.ExersiceType = Enum.Parse<ExersiceType>(dto.ExersiceType);

            _exerciseRepository.UpdateExercise(exercise);
            await EnsureSaveChangesAsync();
        }

        private async Task EnsureSaveChangesAsync()
        {
            int changes = await _exerciseRepository.SaveChangesAsync();

            var successAdd = changes > 0;

            if (!successAdd)
            {
                throw new Exception();
            }
        }
    }
}
