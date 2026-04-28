using Microsoft.EntityFrameworkCore;
using MVC_8.Models;

namespace MVC_8.RepoServices
{
    public class CourseRepoService : ICourseRepository
    {
        private readonly TraineesContext _context;

        public CourseRepoService(TraineesContext context)
        {
            _context = context;
        }

        public IEnumerable<Course> GetAll() => _context.Courses.ToList();

        public void AddGrade(TraineeCourse traineeCourse)
        {
            _context.TraineeCourses.Update(traineeCourse);
            _context.SaveChanges();
        }

        public IEnumerable<TraineeCourse> GetTraineeGrades(int traineeId)
        {
            return _context.TraineeCourses
                .Include(tc => tc.Course)
                .Where(tc => tc.TraineeID == traineeId)
                .ToList();
        }
    }
}
