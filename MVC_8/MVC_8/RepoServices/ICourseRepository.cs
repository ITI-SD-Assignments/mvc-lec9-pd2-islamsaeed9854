using MVC_8.Models;

namespace MVC_8.RepoServices
{
    public interface ICourseRepository
    {
        IEnumerable<Course> GetAll();
        void AddGrade(TraineeCourse traineeCourse);
        IEnumerable<TraineeCourse> GetTraineeGrades(int traineeId);
    }
}
