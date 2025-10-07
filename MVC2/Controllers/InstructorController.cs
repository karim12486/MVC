using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC2.Models;
using MVC2.Repositories;

namespace MVC2.Controllers
{
    public class InstructorController : Controller
    {
        private readonly IInstructorRepository _instructorRepo;
        private readonly IDepartmentRepository _departmentRepo;

        public InstructorController(IInstructorRepository instructorRepo, IDepartmentRepository departmentRepo)
        {
            _instructorRepo = instructorRepo;
            _departmentRepo = departmentRepo;
        }

        public IActionResult Index()
        {
            var instructors = _instructorRepo.GetAll();
            return View(instructors);
        }

        public IActionResult Details(int id)
        {
            var instructor = _instructorRepo.GetById(id);
            if (instructor == null)
                return NotFound();

            return View(instructor);
        }

        [HttpGet]
        public IActionResult Add()
        {
            ViewData["DepartmentId"] = new SelectList(_departmentRepo.GetAll(), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add([Bind("Id,Name,Address,Age,salary,Degree,DepartmentId")] Instructor instructor)
        {
            ModelState.Remove("Department");
            ModelState.Remove("CourseAssignments");

            if (ModelState.IsValid)
            {
                _instructorRepo.Add(instructor);
                return RedirectToAction(nameof(Index));
            }

            ViewData["DepartmentId"] = new SelectList(_departmentRepo.GetAll(), "Id", "Name", instructor.DepartmentId);
            return View(instructor);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var instructor = _instructorRepo.GetById(id);
            if (instructor == null)
                return NotFound();

            ViewData["DepartmentId"] = new SelectList(_departmentRepo.GetAll(), "Id", "Name", instructor.DepartmentId);
            return View(instructor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("Id,Name,Address,Age,salary,Degree,DepartmentId")] Instructor instructor)
        {
            if (id != instructor.Id)
                return NotFound();

            ModelState.Remove("Department");
            ModelState.Remove("CourseAssignments");

            if (ModelState.IsValid)
            {
                try
                {
                    _instructorRepo.Edit(instructor);
                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    if (!_instructorRepo.Exists(instructor.Id))
                        return NotFound();
                    throw;
                }
            }

            ViewData["DepartmentId"] = new SelectList(_departmentRepo.GetAll(), "Id", "Name", instructor.DepartmentId);
            return View(instructor);
        }

        public IActionResult Delete(int id)
        {
            var instructor = _instructorRepo.GetById(id);
            if (instructor == null)
                return NotFound();

            return View(instructor);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _instructorRepo.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
