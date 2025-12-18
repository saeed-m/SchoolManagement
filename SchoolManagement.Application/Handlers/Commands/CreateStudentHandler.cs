using MediatR;
using SchoolManagement.Application.Commands;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Domain.Repositories;

namespace SchoolManagement.Application.Handlers.Commands
{
    public class CreateStudentHandler : IRequestHandler<CreateStudentCommand, Guid>
    {
        private readonly IStudentRepository _studentRepository;

        public CreateStudentHandler(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<Guid> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
        {
            var student = new Student(Guid.NewGuid(), request.Name, request.Email);
            await _studentRepository.AddAsync(student);
            return student.Id;
        }
    }
}
