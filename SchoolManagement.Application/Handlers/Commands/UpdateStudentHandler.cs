using MediatR;
using SchoolManagement.Application.Commands;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Domain.Repositories;

namespace SchoolManagement.Application.Handlers.Commands
{
    public class UpdateStudentHandler : IRequestHandler<UpdateStudentCommand, Unit>
    {
        private readonly IStudentRepository _studentRepository;

        public UpdateStudentHandler(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<Unit> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
        {
            var student = await _studentRepository.GetByIdAsync(request.Id)
                ?? throw new KeyNotFoundException("Student not found");

            // In real DDD: add methods like student.UpdateName(...) and student.UpdateEmail(...)
            // For simplicity, we'll use reflection or direct access (not ideal, but common in early stages)
            // Better: add methods to Student entity
            typeof(Student).GetProperty("Name")?.SetValue(student, request.Name);
            typeof(Student).GetProperty("Email")?.SetValue(student, request.Email);

            await _studentRepository.UpdateAsync(student);
            return Unit.Value;
        }
    }
}