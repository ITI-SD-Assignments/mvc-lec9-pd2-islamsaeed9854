using Microsoft.AspNetCore.Mvc;
using MVC_8.Models;
using MVC_8.RepoServices;

namespace MVC_8.Controllers
{
    [Route("Tracks")]
    public class TrackController : Controller
    {
        private readonly ITrackRepository _trackRepo;

        public TrackController(ITrackRepository trackRepo)
        {
            _trackRepo = trackRepo;
        }


        [Route("All")]
        [Route("")]
        public IActionResult Index()
        {
            var tracks = _trackRepo.GetAll();
            return View(tracks);
        }

        [HttpGet("CreateNew")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost("CreateNew")]
        public IActionResult Create(Track track)
        {
            if (ModelState.IsValid)
            {
                _trackRepo.Insert(track);
                return RedirectToAction(nameof(Index));
            }
            return View(track);
        }

        [HttpGet("Modify/{id:int:min(1)}")]
        public IActionResult Edit(int id)
        {
            var track = _trackRepo.GetById(id);
            if (track == null) return NotFound();

            return View(track);
        }

        [HttpPost("Modify/{id:int:min(1)}")]
        public IActionResult Edit(Track track)
        {
            if (ModelState.IsValid)
            {
                _trackRepo.Update(track);
                return RedirectToAction(nameof(Index));
            }
            return View(track);
        }
        [HttpGet("Remove/{id:int:min(1)}")]
        public IActionResult Delete(int id)
        {
            _trackRepo.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
