using SchoolManagement.Domain.Entities;
namespace SchoolManagement.Domain.Repositories
{
    public interface ICourseRepository
    {
        Task<Course?> GetByIdAsync(Guid id);
        Task<IEnumerable<Course>> GetAllAsync();
        Task AddAsync(Course course);
        Task UpdateAsync(Course course);
        Task DeleteAsync(Guid id);
        Task<List<Course>> GetByIdsAsync(IEnumerable<Guid> ids);
    }
}
