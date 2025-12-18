using MediatR;
using SchoolManagement.Application.DTOs;
using SchoolManagement.Application.Queries;
using SchoolManagement.Domain.Repositories;


namespace SchoolManagement.Application.Handlers.Queries
{
    public class GetStudentDetailsHandler : IRequestHandler<GetStudentDetailsQuery, StudentDetailsDto?>
    {
        private readonly IStudentRepository _studentRepository;
        private readonly ICourseRepository _courseRepository;

        public GetStudentDetailsHandler(IStudentRepository studentRepository, ICourseRepository courseRepository)
        {
            _studentRepository = studentRepository;
            _courseRepository = courseRepository;
        }

        public async Task<StudentDetailsDto?> Handle(GetStudentDetailsQuery request, CancellationToken cancellationToken)
        {
            var student = await _studentRepository.GetByIdAsync(request.StudentId, includeEnrollments: true);
            if (student == null) return null;

            var courseIds = student.Enrollments.Select(e => e.CourseId).ToList();
            var courses = await _courseRepository.GetByIdsAsync(courseIds); // You'll need this method

            var enrolledCourses = student.Enrollments
                .Join(courses,
                    e => e.CourseId,
                    c => c.Id,
                    (e, c) => new EnrolledCourseDto(c.Id, c.Title, e.EnrollmentDate))
                .ToList();

            return new StudentDetailsDto(student.Id, student.Name, student.Email, enrolledCourses);
        }
    }
}