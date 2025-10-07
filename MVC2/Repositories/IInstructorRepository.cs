using MVC2.Models;

namespace MVC2.Repositories
{
    public interface IInstructorRepository
    {
        IEnumerable<Instructor> GetAll();
        Instructor? GetById(int id);
        void Add(Instructor instructor);
        void Edit(Instructor instructor);
        void Delete(int id);
        bool Exists(int id);
        void Save();
    }
}
