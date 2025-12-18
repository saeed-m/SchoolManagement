using Microsoft.EntityFrameworkCore;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Domain.Repositories;
using SchoolManagement.Infrastructure.Persistence;
using System.Collections.Immutable;

namespace SchoolManagement.Infrastructure.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;
        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Student> GetByIdAsync(Guid id)
        {
            return await _context.Students.Include(s => s.Enrollments)
                .FirstOrDefaultAsync(s => s.Id == id);
        }
        public async Task<Student?> GetByIdAsync(Guid id, bool includeEnrollments = false)
        {
            var query = _context.Students.AsQueryable();
            if (includeEnrollments)
                query = query.Include(s => s.Enrollments);
            return await query.FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task AddAsync(Student student)
        {
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            
            var exist=await GetByIdAsync(id);
            if (exist != null) { 
                 _context.Students.Remove(exist);
                await _context.SaveChangesAsync();
            }

        }

        public async Task<IEnumerable<Student>> GetAllAsync()
        {
            return await _context.Students.ToListAsync();
        }

        

        public async Task UpdateAsync(Student student)
        {
            var exist = await GetByIdAsync(student.Id);
            if (exist != null)
            {
                _context.Students.Update(student);
            }

        }
    }
}
