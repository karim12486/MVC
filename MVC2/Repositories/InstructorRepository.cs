using Microsoft.EntityFrameworkCore;
using MVC2.Data;
using MVC2.Models;

namespace MVC2.Repositories
{
    public class InstructorRepository : IInstructorRepository
    {
        private readonly ApplicationDbContext _context;

        public InstructorRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Instructor> GetAll()
        {
            return _context.Instructors
                .Include(i => i.Department)
                .ToList();
        }

        public Instructor? GetById(int id)
        {
            return _context.Instructors
                .Include(i => i.Department)
                .FirstOrDefault(i => i.Id == id);
        }

        public void Add(Instructor instructor)
        {
            _context.Instructors.Add(instructor);
            Save();
        }

        public void Edit(Instructor instructor)
        {
            _context.Instructors.Update(instructor);
            Save();
        }

        public void Delete(int id)
        {
            var instructor = _context.Instructors.Find(id);
            if (instructor != null)
            {
                _context.Instructors.Remove(instructor);
                Save();
            }
        }

        public bool Exists(int id)
        {
            return _context.Instructors.Any(e => e.Id == id);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
