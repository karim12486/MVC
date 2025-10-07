using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC2.Models;
using MVC2.Filters;
using MVC2.Repositories;

namespace MVC2.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentRepository _studentRepo;
        private readonly IDepartmentRepository _departmentRepo;

        public StudentController(IStudentRepository studentRepo, IDepartmentRepository departmentRepo)
        {
            _studentRepo = studentRepo;
            _departmentRepo = departmentRepo;
        }

        public IActionResult Index()
        {
            var students = _studentRepo.GetAll();
            return View(students);
        }

        //[CheckUserFilter]
        public IActionResult Details(int id)
        {
            string? userType = HttpContext.Items["UserType"] as string;

            var student = _studentRepo.GetById(id);
            if (student == null)
                return NotFound();

            ViewBag.UserType = userType;
            return View(student);
        }

        [HttpGet]
        public IActionResult Add()
        {
            ViewBag.Departments = new SelectList(_departmentRepo.GetAll(), "Id", "Name");
            return View();
        }

        [HttpPost]
        public IActionResult Add(Student student)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = new SelectList(_departmentRepo.GetAll(), "Id", "Name", student.DepartmentId);
                return View(student);
            }

            try
            {
                _studentRepo.Add(student);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.InnerException?.Message ?? ex.Message);
                ViewBag.Departments = new SelectList(_departmentRepo.GetAll(), "Id", "Name", student.DepartmentId);
                return View(student);
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var student = _studentRepo.GetById(id);
            if (student == null)
                return NotFound();

            ViewBag.Departments = new SelectList(_departmentRepo.GetAll(), "Id", "Name", student.DepartmentId);
            return View(student);
        }

        [HttpPost]
        public IActionResult Edit(Student student)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = new SelectList(_departmentRepo.GetAll(), "Id", "Name", student.DepartmentId);
                return View(student);
            }

            try
            {
                _studentRepo.Edit(student);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.InnerException?.Message ?? ex.Message);
                ViewBag.Departments = new SelectList(_departmentRepo.GetAll(), "Id", "Name", student.DepartmentId);
                return View(student);
            }
        }

        public IActionResult Delete(int id)
        {
            var student = _studentRepo.GetById(id);
            if (student == null)
                return NotFound();

            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _studentRepo.Delete(id);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // لو في علاقات تمنع الحذف
                ModelState.AddModelError("", ex.InnerException?.Message ?? ex.Message);
                var student = _studentRepo.GetById(id);
                return View("Delete", student);
            }
        }

        public IActionResult TestException()
        {
            throw new Exception("Test exception — something went wrong!");
        }
    }
}
