using MVC_8.Models;

namespace MVC_8.RepoServices
{
    public interface ITrackRepository
    {
        IEnumerable<Track> GetAll();
        Track GetById(int id);
        void Insert(Track track);
        void Update(Track track);
        void Delete(int id);
    }
}
