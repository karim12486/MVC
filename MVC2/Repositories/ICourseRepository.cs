using MVC2.Models;

namespace MVC2.Repositories
{
    public interface ICourseRepository
    {
        IEnumerable<Course> GetAll();
        Course GetById(int id);
        void Add(Course course);
        void Update(Course course);
        void Delete(int id);
        bool ExistsByName(string name, int? excludeId = null);
        void Save();
    }
}
