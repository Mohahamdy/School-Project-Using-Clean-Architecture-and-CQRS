using MediatR;
using School.Core.Feature.Students.Queries.Models;
using School.Data.Entities;
using School.Service.Interfaces;

namespace School.Core.Feature.Students.Queries.Handlers
{
    public class StudentHandler(IStudentService studentService) : IRequestHandler<GetAllStudentsQuery, List<Student>>
    {
        #region Fields
        private readonly IStudentService _studentService = studentService;
        #endregion

        #region Handler Methods
        public async Task<List<Student>> Handle(GetAllStudentsQuery request, CancellationToken cancellationToken)
        {
            return await _studentService.GetAllAsync();
        }
        #endregion

    }
}
