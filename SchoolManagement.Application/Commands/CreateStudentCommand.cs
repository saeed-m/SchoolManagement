using MediatR;
namespace SchoolManagement.Application.Commands
{
    public class CreateStudentCommand : IRequest<Guid>
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
