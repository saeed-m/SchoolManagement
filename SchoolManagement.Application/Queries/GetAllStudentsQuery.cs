using MediatR;
using SchoolManagement.Application.DTOs;

namespace SchoolManagement.Application.Queries
{
    public class GetAllStudentsQuery : IRequest<List<StudentDto>>
    {
    }
}
