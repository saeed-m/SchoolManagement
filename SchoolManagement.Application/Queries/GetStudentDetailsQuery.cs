using MediatR;
using SchoolManagement.Application.DTOs;

namespace SchoolManagement.Application.Queries
{
    public class GetStudentDetailsQuery : IRequest<StudentDetailsDto?>
    {
        public Guid StudentId { get; set; }
    }
}
