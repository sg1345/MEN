using MEN.Services.Models.Exercise;

namespace MEN.Services.Core.Contracts
{
    public interface IExerciseService
    {
        Task<IEnumerable<ExerciseDto>> GetAllExercisesAsync();
        Task<ExerciseDto> GetExerciseAsync(Guid id);
        Task AddExerciseAsync(ExerciseDto dto);
        Task UpdateExerciseAsync(ExerciseDto dto);
        Task DeleteExerciseAsync(Guid id);
    }
}
