using MEN.Data.Models.Enum;

namespace MEN.Services.Models.Exercise
{
    public class ExerciseDto
    {      
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string ExersiceType { get; set; } = string.Empty;
        //public bool IsCustom { get; set; } = false;
        //public bool IsDeleted { get; set; }
    }
}
