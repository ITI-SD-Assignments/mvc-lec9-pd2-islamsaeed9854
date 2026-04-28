using MVC_8.Models;

namespace MVC_8.RepoServices
{
    public class TrackRepoService : ITrackRepository
    {
        private readonly TraineesContext _context;

        public TrackRepoService(TraineesContext context)
        {
            _context = context;
        }

        public IEnumerable<Track> GetAll()
        {
            return _context.Tracks.ToList();
        }

        public Track GetById(int id)
        {
            return _context.Tracks.FirstOrDefault(t => t.ID == id);
        }

        public void Insert(Track track)
        {
            _context.Tracks.Add(track);
            _context.SaveChanges();
        }

        public void Update(Track track)
        {
            _context.Tracks.Update(track);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var track = _context.Tracks.Find(id);
            if (track != null)
            {
                _context.Tracks.Remove(track);
                _context.SaveChanges();
            }
        }
    }
}
