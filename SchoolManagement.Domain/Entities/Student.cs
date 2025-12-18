namespace SchoolManagement.Domain.Entities
{
    public class Student
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public string Email { get; private set; }

        private readonly List<Enrollment> _enrollments = [];
        public IReadOnlyCollection<Enrollment> Enrollments => _enrollments.AsReadOnly();

        private Student() { }

        public Student(Guid id,string name,string email)
        {
            Id = id == Guid.Empty ? Guid.NewGuid() : id;
            Name = name ??throw new ArgumentNullException(nameof(name));
            Email = email ??throw new ArgumentNullException(nameof(email));

            

        }

        public void EnrollInCourse(Course course, DateTime enrollmentDate)

        {
            if (course == null) throw new ArgumentNullException(nameof(course));
            if (_enrollments.Any(e => e.CourseId == course.Id)) throw new InvalidOperationException("Max courses reached.");

            // Business rule: Max 5 courses
            if (_enrollments.Count >= 5) throw new InvalidOperationException("Max courses reached.");

            _enrollments.Add(new Enrollment(Guid.NewGuid(), Id, course.Id, enrollmentDate));



        }
    }
}
