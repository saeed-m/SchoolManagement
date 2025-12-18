using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagement.Domain.Entities
{
    public class Enrollment
    {
        public Guid Id { get; private set; }
        public Guid StudentId { get; private set; }
        public Guid CourseId { get; private set; }
        public DateTime EnrollmentDate { get; private set; }

        internal Enrollment(Guid id, Guid studentId,Guid courseId, DateTime enrollmentDate)
        {
            Id = id;
            StudentId = studentId;
            CourseId = courseId;
            EnrollmentDate = enrollmentDate;
        }
    }
}
