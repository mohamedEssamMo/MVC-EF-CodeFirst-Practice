using Microsoft.AspNetCore.Mvc;
using WebApplication1.DataContext;
using WebApplication1.Models;
using WebApplication1.Repos;
using WebApplication1.viewModels;

namespace WebApplication1.Controllers
{
    public class DepartmentController : Controller
    {
        IRepo<Department> DRepo;

        public DepartmentController(IRepo<Department> _dRepo)
        {
            DRepo = _dRepo;
        }

        public IActionResult create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Department dept)
        {
            if(ModelState.IsValid)
            {
                DRepo.Add(dept);
                return RedirectToAction("Index");
            }
            return View();
            
        }

        public IActionResult Details(int? deptid)
        {
            if(deptid == null) return NotFound();
            Department dept = DRepo.GetById(deptid.Value);
            if(dept == null)
            {
                return NotFound();
            }
            Student std = new Student() { Id = 1, Name = "ali", Age = 33, deptNum = 2 };
            DetailsViewModel detailsViewModel = new DetailsViewModel() { Student = std , Department = dept };
            return View(dept);
        }

        public IActionResult Delete(int id)
        {
            DRepo.DeleteById(id);
            return RedirectToAction("index");
        }

        public IActionResult Edit(int deptid)
        {
            var result = DRepo.GetById(deptid);
            return View(result);
        }
        [HttpPost]
        public IActionResult Edit(Department dept)
        {

            if (ModelState.IsValid)
            {
                DRepo.Update(dept);    
                return RedirectToAction("index");        
            }
            else return View();
            
        }

        public IActionResult Index()
        {
            var res = DRepo.GetAll();
            return View(res);
        }
    }
}
