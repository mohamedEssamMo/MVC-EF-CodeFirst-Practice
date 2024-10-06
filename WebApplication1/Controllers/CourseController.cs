using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Repos;

namespace WebApplication1.Controllers
{
    public class CourseController : Controller
    {

        IRepo<Course> CRepo;


        public CourseController(IRepo<Course> _CRepo)
        {
            CRepo = _CRepo;
        }


        public IActionResult Index()
        {
            var res = CRepo.GetAll();
            return View(res);
        }

        public IActionResult create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Course course)
        {
            if (ModelState.IsValid)
            {
                CRepo.Add(course);
                return RedirectToAction("Index");
            }
            else
            {
                return View(course);
            }

        }

        public IActionResult Details(int? id)
        {
            if (!id.HasValue) return NotFound();
            Course course = CRepo.GetById(id.Value);
            if (course == null)
            {
                return NotFound();
            }
            return View(course);
        }

        public IActionResult Delete(int id)
        {
            CRepo.DeleteById(id);
            return RedirectToAction("index");
        }

        public IActionResult Edit(int id)
        {
            var course = CRepo.GetById(id);
            if (course == null)
            {
                return NotFound();
            }
            ViewBag.depts = CRepo.GetAll();
            ViewData["Name"] = course.name;
            ViewData["hours"] = course.Hours;
            ViewData["description"] = course.description;
            ViewData["capacity"] = course.capacity;
            return View();
        }

        [HttpPost]
        public IActionResult Edit(Course course)
        {

            if (ModelState.IsValid)
            {
                CRepo.Update(course);
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.depts = CRepo.GetAll().ToList();
                return View(course);
            }

        }
    }
}
