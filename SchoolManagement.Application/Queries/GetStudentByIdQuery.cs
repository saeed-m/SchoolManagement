using MediatR;
using SchoolManagement.Application.DTOs;

namespace SchoolManagement.Application.Queries
{
    public class GetStudentByIdQuery : IRequest<StudentDto?>
    {
        public Guid Id { get; set; }
    }
}
