using MEN.Data.Models;
using MEN.Data.Models.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MEN.Data.Configuration
{
    public class ExerciseConfiguration : IEntityTypeConfiguration<Exercise>
    {
        public void Configure(EntityTypeBuilder<Exercise> entity)
        {
            entity.HasData(SeedExercises());
        }

        private Exercise[] SeedExercises()
        {
            return
            [
                //Chest
                new Exercise
                {
                    Id = Guid.Parse("4cd55940-61fc-4ebc-8994-fceaffa2e47b"),
                    Name = "Bench Press",
                    Category = Category.Chest,
                    ExersiceType = ExersiceType.Weightlifting,
                    IsCustom = false
                },
                new Exercise
                {
                    Id = Guid.Parse("7a1c4b2e-9d31-4f8a-b210-1102a3b4c501"),
                    Name = "Incline Dumbbell Press",
                    Category = Category.Chest,
                    ExersiceType = ExersiceType.Weightlifting,
                    IsCustom = false
                },
                new Exercise
                {
                    Id = Guid.Parse("8b2d5c3f-0e42-409b-c321-1102a3b4c502"),
                    Name = "Push-Ups",
                    Category = Category.Chest,
                    ExersiceType = ExersiceType.Bodyweight,
                    IsCustom = false
                },
                new Exercise
                {
                    Id = Guid.Parse("9c3e6d40-1f53-41ac-d432-1102a3b4c503"),
                    Name = "Cable Chest Fly",
                    Category = Category.Chest,
                    ExersiceType = ExersiceType.Weightlifting,
                    IsCustom = false
                },

                //Legs
                new Exercise
                {
                    Id = Guid.Parse("00f5d487-6088-4608-a6b3-bee3bab55bc0"),
                    Name = "Squat",
                    Category = Category.Legs,
                    ExersiceType = ExersiceType.Weightlifting,
                    IsCustom = false
                },
                new Exercise 
                { 
                    Id = Guid.Parse("d072a184-5397-45e0-1876-1102a3b4c507"), 
                    Name = "Romanian Deadlift", 
                    Category = Category.Legs, 
                    ExersiceType = ExersiceType.Weightlifting, 
                    IsCustom = false 
                },
                new Exercise 
                { 
                    Id = Guid.Parse("e183b295-64a8-46f1-2987-1102a3b4c508"), 
                    Name = "Leg Press", 
                    Category = Category.Legs, 
                    ExersiceType = ExersiceType.Weightlifting, 
                    IsCustom = false 
                },
                new Exercise 
                { 
                    Id = Guid.Parse("f294c3a6-75b9-4702-3a98-1102a3b4c509"), 
                    Name = "Walking Lunges", 
                    Category = Category.Legs, 
                    ExersiceType = ExersiceType.Bodyweight, 
                    IsCustom = false 
                },

                //Cardio
                new Exercise
                {
                    Id = Guid.Parse("2888a3ec-1455-4083-98dd-cad9a1ca33d5"),
                    Name = "Outdoor Run",
                    Category = Category.Cardio,
                    ExersiceType = ExersiceType.Distance,
                    IsCustom = false
                },
                new Exercise 
                { 
                    Id = Guid.Parse("58fa290c-db1f-4d68-905e-1102a3b4c515"), 
                    Name = "Cycling", 
                    Category = Category.Cardio, 
                    ExersiceType = ExersiceType.Distance, 
                    IsCustom = false 
                },
                new Exercise 
                { 
                    Id = Guid.Parse("690b3a1d-ec20-4e79-a16f-1102a3b4c516"), 
                    Name = "Rowing Machine", 
                    Category = Category.Cardio, 
                    ExersiceType = ExersiceType.Distance, 
                    IsCustom = false 
                },


                //Back
                new Exercise
                    {
                        Id = Guid.Parse("af8629e2-17ce-41bd-9182-25f235d50e1f"),
                        Name = "Bodyweight Pull-Ups",
                        Category = Category.Back,
                        ExersiceType = ExersiceType.Bodyweight,
                        IsCustom = false
                    },
                new Exercise 
                { 
                    Id = Guid.Parse("ad4f7e51-2064-42bd-e543-1102a3b4c504"), 
                    Name = "Barbell Deadlift", 
                    Category = Category.Back, 
                    ExersiceType = ExersiceType.Weightlifting, 
                    IsCustom = false 
                },
                new Exercise 
                { 
                    Id = Guid.Parse("be508f62-3175-43ce-f654-1102a3b4c505"), 
                    Name = "Lat Pulldown", 
                    Category = Category.Back, 
                    ExersiceType = ExersiceType.Weightlifting, 
                    IsCustom = false 
                },
                new Exercise 
                { Id = Guid.Parse("cf619073-4286-44df-0765-1102a3b4c506"), 
                    Name = "Seated Cable Row", 
                    Category = Category.Back, 
                    ExersiceType = ExersiceType.Weightlifting, 
                    IsCustom = false 
                },

                // Shoulders
                new Exercise 
                { 
                    Id = Guid.Parse("03a5d4b7-86ca-4813-4b09-1102a3b4c510"), 
                    Name = "Overhead Barbell Press", 
                    Category = Category.Shoulders, 
                    ExersiceType = ExersiceType.Weightlifting, 
                    IsCustom = false 
                },
                new Exercise 
                { Id = Guid.Parse("14b6e5c8-97db-4924-5c1a-1102a3b4c511"), 
                    Name = "Dumbbell Lateral Raise", 
                    Category = Category.Shoulders, 
                    ExersiceType = ExersiceType.Weightlifting, 
                    IsCustom = false 
                },

                // Arms
                new Exercise 
                { 
                    Id = Guid.Parse("25c7f6d9-a8ec-4a35-6d2b-1102a3b4c512"), 
                    Name = "Barbell Bicep Curl", 
                    Category = Category.Arms, 
                    ExersiceType = ExersiceType.Weightlifting, 
                    IsCustom = false 
                },
                new Exercise 
                { 
                    Id = Guid.Parse("36d807ea-b9fd-4b46-7e3c-1102a3b4c513"), 
                    Name = "Tricep Rope Pushdown", 
                    Category = Category.Arms, 
                    ExersiceType = ExersiceType.Weightlifting, 
                    IsCustom = false 
                },

                // Core
                new Exercise 
                { 
                    Id = Guid.Parse("47e918fb-ca0e-4c57-8f4d-1102a3b4c514"), 
                    Name = "Plank", 
                    Category = Category.Core, 
                    ExersiceType = ExersiceType.Bodyweight, 
                    IsCustom = false 
                },
            ];
        }
    }
}
