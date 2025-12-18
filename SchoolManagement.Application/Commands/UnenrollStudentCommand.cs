using MediatR;

namespace SchoolManagement.Application.Commands
{
    public class UnenrollStudentCommand : IRequest<Unit>
    {
        public Guid StudentId { get; set; }
        public Guid CourseId { get; set; }
    }
}
