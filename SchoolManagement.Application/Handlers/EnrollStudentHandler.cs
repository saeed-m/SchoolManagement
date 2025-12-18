using MediatR;
using SchoolManagement.Application.Commands;
using SchoolManagement.Domain.Repositories;

namespace SchoolManagement.Application.Handlers
{
    public class EnrollStudentHandler : IRequestHandler<EnrollStudentCommand,Unit>
    {
        private readonly IStudentRepository _studentRepo;
        private readonly ICourseRepository _courseRepo;

        public EnrollStudentHandler(IStudentRepository studentRepo, ICourseRepository courseRepo)
        {
            _studentRepo = studentRepo;
            _courseRepo = courseRepo;
        }

        public async Task<Unit> Handle(EnrollStudentCommand request, CancellationToken cancellationToken)
        {
            var student = await _studentRepo.GetByIdAsync(request.StudentId);
            var course = await _courseRepo.GetByIdAsync(request.CourseId);
            student.EnrollInCourse(course, request.EnrollmentDate);
            await _studentRepo.UpdateAsync(student);
            return Unit.Value;
        }
    }
}
