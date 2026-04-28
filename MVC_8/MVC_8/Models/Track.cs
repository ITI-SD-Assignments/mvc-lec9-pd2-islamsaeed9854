using System.ComponentModel.DataAnnotations;

namespace MVC_8.Models
{
    public class Track
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Track name is required.")]
        [MaxLength(50, ErrorMessage = "Name cannot exceed 50 characters.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Track description is required.")]
        public string Description { get; set; }

        public ICollection<Trainee> Trainees { get; set; } = new HashSet<Trainee>();
    }
}
