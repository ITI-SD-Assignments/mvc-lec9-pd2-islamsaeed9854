using System.ComponentModel.DataAnnotations;

namespace MVC_8.Models
{
    public class Course
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Course topic is required.")]
        public string Topic { get; set; }

        [Required(ErrorMessage = "Grade is required.")]
        [Range(0, 100, ErrorMessage = "Grade must be between 0 and 100.")]
        public float Grade { get; set; }
        public ICollection<TraineeCourse> TraineeCourses { get; set; } = new HashSet<TraineeCourse>();
    }
}
