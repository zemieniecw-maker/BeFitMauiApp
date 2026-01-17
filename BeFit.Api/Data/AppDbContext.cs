using BeFit.Api.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Api.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<ExerciseType> ExerciseTypes => Set<ExerciseType>();
    public DbSet<TrainingSession> TrainingSessions => Set<TrainingSession>();
    public DbSet<PerformedExercise> PerformedExercises => Set<PerformedExercise>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<TrainingSession>()
            .HasMany(s => s.PerformedExercises)
            .WithOne(p => p.TrainingSession!)
            .HasForeignKey(p => p.TrainingSessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<PerformedExercise>()
            .HasOne(p => p.ExerciseType)
            .WithMany()
            .HasForeignKey(p => p.ExerciseTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ExerciseType>()
            .HasIndex(x => x.Name)
            .IsUnique();
    }
}
