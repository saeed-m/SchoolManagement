namespace SchoolManagement.Application.DTOs
{
    public record StudentDetailsDto(Guid Id, string Name, string Email, List<EnrolledCourseDto> Courses);
}
