using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC2.Models;
using MVC2.Repositories;
using MVC2.Repository;

namespace MVC2.Controllers
{
    public class CourseController : Controller
    {
        private readonly ICourseRepository _repo;

        public CourseController(ICourseRepository repo)
        {
            _repo = repo;
        }
        

        public IActionResult Index()
        {
            var courses = _repo.GetAll();
            ViewBag.LastCourse = HttpContext.Session.GetString("LastCourse");
            ViewBag.TotalAdded = HttpContext.Session.GetInt32("TotalAdded") ?? 0;
            ViewBag.Message = TempData["Message"];
            ViewBag.LastCourseCookie = Request.Cookies["LastCourseCookie"];
            return View(courses);
        }

        public IActionResult Add() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Course course)
        {
            if (!ModelState.IsValid) return View(course);

            if (course.MinDegree >= course.Degree)
            {
                ModelState.AddModelError(nameof(course.MinDegree), "MinDegree must be less than Degree");
                return View(course);
            }

            if (_repo.ExistsByName(course.Name))
            {
                ModelState.AddModelError(nameof(course.Name), "Course name must be unique");
                return View(course);
            }

            _repo.Add(course);
            _repo.Save();

            HttpContext.Session.SetString("LastCourse", course.Name);
            int count = (HttpContext.Session.GetInt32("TotalAdded") ?? 0) + 1;
            HttpContext.Session.SetInt32("TotalAdded", count);
            TempData["Message"] = $"Course '{course.Name}' added successfully!";

            Response.Cookies.Append("LastCourseCookie", course.Name, new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddMinutes(60),
                HttpOnly = true
            });

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var course = _repo.GetById(id);
            if (course == null) return NotFound();
            return View(course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Course course)
        {
            if (!ModelState.IsValid) return View(course);

            if (course.MinDegree >= course.Degree)
            {
                ModelState.AddModelError("", "MinDegree must be less than Degree");
                return View(course);
            }

            if (_repo.ExistsByName(course.Name, course.Id))
            {
                ModelState.AddModelError("Name", "Course name must be unique");
                return View(course);
            }

            _repo.Update(course);
            _repo.Save();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var course = _repo.GetById(id);
            if (course == null) return NotFound();
            return View(course);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var course = _repo.GetById(id);
            if (course == null) return NotFound();

            if (course.Enrollments != null && course.Enrollments.Any())
            {
                ModelState.AddModelError("", "لا يمكنك حذف هذا الكورس لأنه مرتبط بتسجيلات (Enrollments).");
                return View("Delete", course);
            }

            _repo.Delete(id);
            _repo.Save();

            return RedirectToAction("Index");
        }
    }
}

