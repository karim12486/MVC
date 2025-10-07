using MVC2.Models;

namespace MVC2.Repositories
{
    public interface IStudentRepository
    {
        IEnumerable<Student> GetAll();
        Student? GetById(int id);
        void Add(Student student);
        void Edit(Student student);
        void Delete(int id);
    }
}
