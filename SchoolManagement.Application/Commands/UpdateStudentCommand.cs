using MediatR;

namespace SchoolManagement.Application.Commands
{
    public class UpdateStudentCommand : IRequest<Unit>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
