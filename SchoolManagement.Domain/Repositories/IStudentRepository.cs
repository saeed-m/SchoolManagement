using SchoolManagement.Domain.Entities;

namespace SchoolManagement.Domain.Repositories
{
    public interface IStudentRepository

    {
        Task<Student> GetByIdAsync(Guid id);
        Task<IEnumerable<Student>> GetAllAsync();
        Task AddAsync(Student student);
        Task UpdateAsync(Student student);
        Task DeleteAsync(Guid id);

        Task<Student?> GetByIdAsync(Guid id, bool includeEnrollments = false);

    }
}
