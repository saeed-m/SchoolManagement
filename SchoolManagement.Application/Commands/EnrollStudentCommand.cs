using MediatR;

namespace SchoolManagement.Application.Commands
{
    public class EnrollStudentCommand : IRequest<Unit>
    {
        public Guid StudentId { get; set; }
        public Guid CourseId { get; set; }
        public DateTime EnrollmentDate { get; set; }
    }


}
