using School.Data.Entities;

namespace School.Infrastructure.Interfaces
{
    public interface IStudentRepository
    {
        Task<List<Student>> GetAllAsync();
    }
}
