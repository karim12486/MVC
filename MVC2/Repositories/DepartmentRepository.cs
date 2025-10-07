using Microsoft.EntityFrameworkCore;
using MVC2.Data;
using MVC2.Models;

namespace MVC2.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly ApplicationDbContext _context;

        public DepartmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Department> GetAll()
        {
            return _context.Departments
                .Include(d => d.Students)
                .Include(d => d.Instructors)
                .ToList();
        }

        public Department? GetById(int id)
        {
            return _context.Departments
                .Include(d => d.Students)
                .Include(d => d.Instructors)
                .FirstOrDefault(d => d.Id == id);
        }

        public void Add(Department department)
        {
            _context.Departments.Add(department);
        }
        public bool Add2(Department department, out string errorMessage)
        {
            // التحقق من المدخلات
            if (department == null)
            {
                errorMessage = "Department data is missing.";
                return false;
            }

            // التحقق من Location
            if (department.Location != "EG" && department.Location != "USA")
            {
                errorMessage = "Location must be either 'EG' or 'USA'.";
                return false;
            }

            _context.Departments.Add(department);
            _context.SaveChanges();

            errorMessage = string.Empty;
            return true;
        }

        public void Edit(Department department)
        {
            _context.Departments.Update(department);
        }

        public void Delete(int id)
        {
            var dept = _context.Departments.Find(id);
            if (dept != null)
                _context.Departments.Remove(dept);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
