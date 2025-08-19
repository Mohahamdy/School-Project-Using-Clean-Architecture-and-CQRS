using Microsoft.EntityFrameworkCore;
using School.Data.Entities;
using School.Infrastructure.Context;
using School.Infrastructure.Interfaces;

namespace School.Infrastructure.Repositories
{
    public class StudentRepository(ApplicationDBContext dBContext) : IStudentRepository
    {
        #region Fields
        private readonly ApplicationDBContext _dBContext = dBContext;
        #endregion

        #region Methods
        public async Task<List<Student>> GetAllAsync()
        {
            return await _dBContext.students.ToListAsync();
        }
        #endregion

    }
}
