using MediatR;
namespace SchoolManagement.Application.Commands
{
    public class DeleteStudentCommand : IRequest<Unit>
    {
        public Guid Id { get; set; }
    }
}
