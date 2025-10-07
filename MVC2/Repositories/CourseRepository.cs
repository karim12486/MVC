using Microsoft.EntityFrameworkCore;
using MVC2.Data;
using MVC2.Models;
using MVC2.Repositories;

namespace MVC2.Repository
{
    public class CourseRepository : ICourseRepository
    {
        private readonly ApplicationDbContext _context;

        public CourseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Course> GetAll()
        {
            return _context.Courses.ToList();
        }

        public Course GetById(int id)
        {
            return _context.Courses.Include(c => c.Enrollments).FirstOrDefault(c => c.Id == id);
        }

        public void Add(Course course)
        {
            _context.Courses.Add(course);
        }

        public void Update(Course course)
        {
            _context.Courses.Update(course);
        }

        public void Delete(int id)
        {
            var course = GetById(id);
            if (course != null)
                _context.Courses.Remove(course);
        }

        public bool ExistsByName(string name, int? excludeId = null)
        {
            return _context.Courses.Any(c =>
                c.Name.Trim().ToLower() == name.Trim().ToLower() &&
                (!excludeId.HasValue || c.Id != excludeId.Value));
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
