using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UMS.Domain.Entities;
using UMS.Domain.Interfaces;
using UMS.Infrastructure.Data;

namespace UMS.Infrastructure.Repositories
{
    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly AppDbContext _context;

        public EnrollmentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Enrollment>> GetByStudentIdAsync(int studentId)
        {
            return await _context.Enrollments
                .Where(e => e.StudentId == studentId)
                .ToListAsync();
        }

        public async Task AddAsync(Enrollment enrollment)
        {
            await _context.Enrollments.AddAsync(enrollment);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateGradeAsync(int enrollmentId, float grade)
        {
            var entity = await _context.Enrollments.FindAsync(enrollmentId);
            if (entity != null)
            {
                entity.Grade = grade;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int enrollmentId)
        {
            var entity = await _context.Enrollments.FindAsync(enrollmentId);
            if (entity != null)
            {
                _context.Enrollments.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
