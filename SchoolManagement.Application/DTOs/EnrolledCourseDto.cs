namespace SchoolManagement.Application.DTOs
{
    public record EnrolledCourseDto(Guid CourseId, string Title, DateTime EnrollmentDate);
}
