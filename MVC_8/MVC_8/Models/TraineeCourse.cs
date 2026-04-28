using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_8.Models
{
    public class TraineeCourse
    {
        [ForeignKey("Trainee")]
        public int TraineeID { get; set; }

        [ForeignKey("Course")]
        public int CourseID { get; set; }

        [Required(ErrorMessage = "Trainee grade is required.")]
        public float Grade { get; set; }

        public Trainee? Trainee { get; set; }
        public Course? Course { get; set; }
    }
}
