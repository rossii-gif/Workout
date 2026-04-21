using System.ComponentModel.DataAnnotations;

namespace Workout.Model
{
    public class User
    {
        internal string Email;

        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string EmailAddress { get; set; } = string.Empty;

        //Navigation properties
        public ICollection<WorkoutLog> WorkoutLogs { get; set; } = new List<WorkoutLog>();

    }
}
