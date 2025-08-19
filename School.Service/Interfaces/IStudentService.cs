using School.Data.Entities;

namespace School.Service.Interfaces
{
    public interface IStudentService
    {
        Task<List<Student>> GetAllAsync();
    }
}
