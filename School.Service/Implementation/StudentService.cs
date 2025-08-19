using School.Data.Entities;
using School.Infrastructure.Interfaces;
using School.Service.Interfaces;

namespace School.Service.Implementation
{
    internal class StudentService(IStudentRepository studentRepository) : IStudentService
    {
        private readonly IStudentRepository _studentRepository = studentRepository;

        public async Task<List<Student>> GetAllAsync()
        {
            return await _studentRepository.GetAllAsync();
        }
    }
}
