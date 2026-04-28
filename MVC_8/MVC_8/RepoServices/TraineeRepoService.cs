using Microsoft.EntityFrameworkCore;
using MVC_8.Models;

namespace MVC_8.RepoServices
{
    public class TraineeRepoService : ITraineeRepository
    {
        private readonly TraineesContext _context;

        public TraineeRepoService(TraineesContext context)
        {
            _context = context;
        }

        public IEnumerable<Trainee> GetAll()
        {
            return _context.Trainees.Include(t => t.Trk).ToList();
        }

        public Trainee GetById(int id)
        {
            return _context.Trainees.Include(t => t.Trk).FirstOrDefault(t => t.ID == id);
        }

        public void Insert(Trainee trainee)
        {
            _context.Trainees.Add(trainee);
            _context.SaveChanges();
        }

        public void Update(Trainee trainee)
        {
            _context.Trainees.Update(trainee);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var trainee = _context.Trainees.Find(id);
            if (trainee != null)
            {
                _context.Trainees.Remove(trainee);
                _context.SaveChanges();
            }
        }

        public IEnumerable<Trainee> GetAllWithGrades()
        {
            return _context.Trainees
                .Include(t => t.Trk) 
                .Include(t => t.TraineeCourses) 
                    .ThenInclude(tc => tc.Course)
                .ToList();
        }
    }
}
