using MVC_8.Models;

namespace MVC_8.RepoServices
{
    public interface ITraineeRepository
    {
        IEnumerable<Trainee> GetAll();
        Trainee GetById(int id);
        void Insert(Trainee trainee);
        void Update(Trainee trainee);
        void Delete(int id);
        IEnumerable<Trainee> GetAllWithGrades();
    }
}
