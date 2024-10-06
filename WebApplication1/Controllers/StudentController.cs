using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.DataContext;
using WebApplication1.Models;
using WebApplication1.Repos;
using WebApplication1.viewModels;

namespace WebApplication1.Controllers
{
    public class StudentController : Controller
    {
        IRepo<Student> SRepo;
        IRepo<Department> DRepo;

        public StudentController(IRepo<Student> sRepo, IRepo<Department> dRepo)
        {
            SRepo = sRepo;
            DRepo = dRepo;
        }

        public IActionResult Index()
        {
            var res = SRepo.GetAll();
            return View(res);
        }

        public IActionResult create()
        {
            ViewBag.depts = DRepo.GetAll();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student std)
        {
            if (ModelState.IsValid)
            {
                SRepo.Add(std);
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.depts = DRepo.GetAll();
                return View(std);
            }

        }

        public IActionResult Details(int? id)
        {
            if (!id.HasValue) return NotFound();
            Student std = SRepo.GetById(id.Value);
            if (std == null)
            {
                return NotFound();
            }
            return View(std);
        }


        public IActionResult Delete(int id)
        {
            SRepo.DeleteById(id);
            return RedirectToAction("index");
        }

        public IActionResult Edit(int id)
        {
            var student = SRepo.GetById(id);
            if (student == null)
            {
                return NotFound();  
            }
            ViewBag.depts = DRepo.GetAll();
            ViewData["Name"] = student.Name;
            ViewData["Age"] = student.Age;
            ViewData["Email"] = student.Email;


            return View();  
        }

        [HttpPost]
        public IActionResult Edit(Student std)
        {
            
            if (ModelState.IsValid) 
            {
                SRepo.Update(std);
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.depts = DRepo.GetAll().ToList();
                return View(std);
            }
            
        }
    }
}
