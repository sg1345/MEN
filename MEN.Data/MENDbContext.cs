using MEN.Data.Configuration;
using MEN.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace MEN.Data
{
    public class MENDbContext : DbContext
    {
        public MENDbContext(DbContextOptions<MENDbContext> options) : base(options)
        {
        }
        public virtual DbSet<Models.Exercise> Exercises { get; set; } = null!;
        public virtual DbSet<Models.WorkoutTemplate> WorkoutTemplates { get; set; } = null!;
        public virtual DbSet<Models.TemplateItem> TemplateItems { get; set; } = null!;
        public virtual DbSet<Models.WorkoutLog> WorkoutLogs { get; set; } = null!;
        public virtual DbSet<Models.WorkoutSet> WorkoutSets { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);     

            //  Exercise to TemplateItem (Restrict Delete - protects templates)
            builder.Entity<TemplateItem>()
                .HasOne(ti => ti.Exercise)
                .WithMany() //adding a collection navigation property in Exercise is optional
                .HasForeignKey(ti => ti.ExerciseId)
                .OnDelete(DeleteBehavior.Restrict);

            //  Exercise to WorkoutSet (Restrict Delete - CRUCIAL: protects past workout history)
            builder.Entity<WorkoutSet>()
                .HasOne(ws => ws.Exercise)
                .WithMany() //adding a collection navigation property in Exercise is optional
                .HasForeignKey(ws => ws.ExerciseId)
                .OnDelete(DeleteBehavior.Restrict);

            //Configurations
            builder.ApplyConfiguration(new ExerciseConfiguration());

        }
    }
}
