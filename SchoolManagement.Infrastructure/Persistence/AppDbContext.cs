using Microsoft.EntityFrameworkCore;
using SchoolManagement.Domain.Entities;

namespace SchoolManagement.Infrastructure.Persistence
{
    public class AppDbContext:DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>().HasKey(s => s.Id);
            modelBuilder.Entity<Student>().OwnsMany(s => s.Enrollments, e =>
            {
                e.WithOwner().HasForeignKey("StudentId");
                e.HasKey("Id");
                e.Property("CourseId");
                e.Property("EnrollmentDate");

            });
            modelBuilder.Entity<Course>().HasKey(c=>c.Id);
        }

    }
}
