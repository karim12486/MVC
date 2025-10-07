using MVC2.Models;

namespace MVC2.Repositories
{
    public interface IDepartmentRepository
    {
        IEnumerable<Department> GetAll();
        Department? GetById(int id);
        void Add(Department department);
        bool Add2(Department department, out string errorMessage);

        void Edit(Department department);
        void Delete(int id);
        void Save();
    }
}
