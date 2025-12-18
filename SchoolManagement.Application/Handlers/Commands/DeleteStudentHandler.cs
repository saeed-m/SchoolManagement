// Handlers/Commands/DeleteStudentHandler.cs
using MediatR;
using SchoolManagement.Application.Commands;
using SchoolManagement.Domain.Repositories;

namespace SchoolManagement.Application.Handlers.Commands
{
    public class DeleteStudentHandler : IRequestHandler<DeleteStudentCommand, Unit>
    {
        private readonly IStudentRepository _studentRepository;

        public DeleteStudentHandler(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<Unit> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
        {
            await _studentRepository.DeleteAsync(request.Id);
            return Unit.Value;
        }
    }
}