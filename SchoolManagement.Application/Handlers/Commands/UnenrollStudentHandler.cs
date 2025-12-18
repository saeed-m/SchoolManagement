// Handlers/Commands/UnenrollStudentHandler.cs
using MediatR;
using SchoolManagement.Application.Commands;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Domain.Repositories;

namespace SchoolManagement.Application.Handlers.Commands
{
    public class UnenrollStudentHandler : IRequestHandler<UnenrollStudentCommand, Unit>
    {
        private readonly IStudentRepository _studentRepository;

        public UnenrollStudentHandler(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<Unit> Handle(UnenrollStudentCommand request, CancellationToken cancellationToken)
        {
            var student = await _studentRepository.GetByIdAsync(request.StudentId, includeEnrollments: true)
                ?? throw new KeyNotFoundException("Student not found");

            var enrollment = student.Enrollments.FirstOrDefault(e => e.CourseId == request.CourseId)
                ?? throw new KeyNotFoundException("Enrollment not found");

            // Remove enrollment (add method to Student entity for better encapsulation)
            typeof(Student)
                .GetField("_enrollments", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?
                .GetValue(student)?
                .GetType()
                .GetMethod("Remove")?
                .Invoke(student.Enrollments, new object[] { enrollment });

            await _studentRepository.UpdateAsync(student);
            return Unit.Value;
        }
    }
}