using MediatR;
using School.Data.Entities;

namespace School.Core.Feature.Students.Queries.Models
{
    public class GetAllStudentsQuery : IRequest<List<Student>>
    {
    }
}
