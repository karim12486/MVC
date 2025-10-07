using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC2.Models;
using MVC2.Repositories;
using MVC2.Middlewares.Filters;
using Microsoft.AspNetCore.Authorization;

namespace MVC2.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentRepository _repo;

        public DepartmentController(IDepartmentRepository repo)
        {
            _repo = repo;
        }

        // GET: Departments/Index
        [Authorize]
        public IActionResult Index()
        {
            var departments = _repo.GetAll();
            return View(departments);
        }

        public IActionResult GetAll()
        {
            var departments = _repo.GetAll()
                .Select(d => new DepartmentVm
                {
                    Id = d.Id,
                    Name = d.Name,
                    Manager = d.Manager,
                    StdCount = d.Students?.Count() ?? 0,
                    InsCount = d.Instructors?.Count() ?? 0,
                    StdNames = d.Students?.Select(s => s.Name).ToList() ?? new List<string>(),
                    InsNames = d.Instructors?.Select(i => i.Name).ToList() ?? new List<string>()
                })
                .ToList();

            return View(departments);
        }

        // GET: Departments/Add
        public IActionResult Add()
        {
            return View();
        }

        // POST: Departments/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Department department)
        {
            if (!ModelState.IsValid)
                return View(department);

            _repo.Add(department);
            _repo.Save();
            return RedirectToAction(nameof(Index));
        }

        // GET: Departments/Add2
        [HttpGet]
        public IActionResult Add2()
        {
            return View();
        }

        // POST: Departments/Add2 (بفلتر AddFooterFilter)
        [HttpPost]
        [AddFooterFilter]
        public IActionResult Add2(Department department)
        {
            if (!ModelState.IsValid)
                return View(department);

            // استخدم الريبو الجديد اللي فيه شرط Location
            if (!_repo.Add2(department, out string error))
            {
                ModelState.AddModelError(string.Empty, error);
                return View(department);
            }

            ViewBag.Success = "Department added successfully!";
            return View(department);
        }

        // GET: Departments/Edit/5
        public IActionResult Edit(int id)
        {
            var department = _repo.GetById(id);
            if (department == null)
                return NotFound();

            return View(department);
        }

        // POST: Departments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Department department)
        {
            if (id != department.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(department);

            _repo.Edit(department);
            _repo.Save();

            return RedirectToAction(nameof(Index));
        }

        // POST: Departments/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            _repo.Delete(id);
            _repo.Save();

            return RedirectToAction(nameof(Index));
        }

        // لتجربة الفلتر ExceptionHandleFilter
        public IActionResult TestException()
        {
            throw new Exception("Test exception — something went wrong!");
        }
    }
}
