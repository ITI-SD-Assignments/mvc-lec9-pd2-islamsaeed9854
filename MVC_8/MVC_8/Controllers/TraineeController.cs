using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_8.Models;
using MVC_8.RepoServices;

namespace MVC_8.Controllers
{
    public class TraineeController : Controller
    {
        private readonly ITraineeRepository _traineeRepo;
        private readonly ITrackRepository _trackRepo;
        private readonly ICourseRepository courseRepo;

        public TraineeController(ITraineeRepository traineeRepo, ITrackRepository trackRepo,ICourseRepository _courseRepo)
        {
            _traineeRepo = traineeRepo;
            _trackRepo = trackRepo;
            courseRepo = _courseRepo;
        }

        public IActionResult Index()
        {
            var trainees = _traineeRepo.GetAll();
            return View(trainees);
        }

        public IActionResult Create()
        {
            ViewBag.TracksList = new SelectList(_trackRepo.GetAll(), "ID", "Name");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Trainee trainee)
        {
            if (ModelState.IsValid)
            {
                _traineeRepo.Insert(trainee);
                return RedirectToAction(nameof(Index));
            }

            ViewBag.TracksList = new SelectList(_trackRepo.GetAll(), "ID", "Name", trainee.TrackID);
            return View(trainee);
        }


        public IActionResult Edit(int id)
        {
            var trainee = _traineeRepo.GetById(id);
            if (trainee == null) return NotFound();

            ViewBag.TracksList = new SelectList(_trackRepo.GetAll(), "ID", "Name", trainee.TrackID);
            return View(trainee);
        }

        [HttpPost]
        public IActionResult Edit(Trainee trainee)
        {
            if (ModelState.IsValid)
            {
                _traineeRepo.Update(trainee);
                return RedirectToAction(nameof(Index));
            }

            ViewBag.TracksList = new SelectList(_trackRepo.GetAll(), "ID", "Name", trainee.TrackID);
            return View(trainee);
        }

        public IActionResult Delete(int id)
        {
            _traineeRepo.Delete(id);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult AddCourseGrade(int id)
        {
            ViewBag.Courses = new SelectList(courseRepo.GetAll(), "ID", "Topic");
            return View(new TraineeCourse { TraineeID = id });
        }

        [HttpPost]
        public IActionResult AddCourseGrade(TraineeCourse tc)
        {
            if (ModelState.IsValid)
            {
                courseRepo.AddGrade(tc);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Courses = new SelectList(courseRepo.GetAll(), "ID", "Topic");
            return View(tc);
        }

        public IActionResult TraineeGrades()
        {
            var trainees = _traineeRepo.GetAllWithGrades();
            return View(trainees);
        }
    }

}
