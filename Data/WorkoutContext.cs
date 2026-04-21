using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Workout.Model;

namespace Workout.Data
{
    public class WorkoutContext : DbContext
    {
        public WorkoutContext(DbContextOptions<WorkoutContext> options)
            : base(options)
        {
        }

        public DbSet<Workout.Model.User> User { get; set; } = default!;
        public DbSet<Workout.Model.Exercise> Exercise { get; set; } = default!;
        public DbSet<Workout.Model.WorkoutLog> WorkoutLog { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //seed data for user table
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Name = "John Doe", Email = "john.doe@example.c" },
                new User { Id = 2, Name = "Jane Smith", Email = "jane.smith@example.c" },
                new User { Id = 3, Name = "Bella Rossi", Email = "bella.rossi@exampl" }
                );
            //seed data for exercise table
            modelBuilder.Entity<Exercise>().HasData(
                new Exercise { Id = 1, Name = "Push-up", Type = Workout.Model.Type.Strength, MuscleGroup = "Chest", Reps = 10, Sets = 3 },
                new Exercise { Id = 2, Name = "Running", Type = Workout.Model.Type.Cardio, Duration = 30 },
                new Exercise { Id = 3, Name = "Squat", Type = Workout.Model.Type.Strength, MuscleGroup = "Legs", Reps = 15, Sets = 4 },
                new Exercise { Id = 4, Name = "Yoga", Type = Workout.Model.Type.Strength, MuscleGroup = "Core", Duration = 15 },
                new Exercise { Id = 5, Name = "Speed Walking", Type = Workout.Model.Type.Cardio, Duration = 20 }
                );

            //seed data for workout log table
            modelBuilder.Entity<WorkoutLog>().HasData(
                new WorkoutLog { Id = 1, Date = DateTime.Today, UserId = 1, ExerciseId = 1 },
                new WorkoutLog { Id = 2, Date = DateTime.Today.AddDays(-1), UserId = 2, ExerciseId = 2 },
                new WorkoutLog { Id = 3, Date = DateTime.Today.AddDays(-2), UserId = 3, ExerciseId = 3 },
                new WorkoutLog { Id = 4, Date = DateTime.Today.AddDays(-3), UserId = 1, ExerciseId = 4 }
                );


        }
    }
}
