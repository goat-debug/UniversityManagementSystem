using System.Collections.Generic;
using System.Threading.Tasks;
using UMS.Domain.Entities;

namespace UMS.Domain.Interfaces
{
    public interface IEnrollmentRepository
    {
        Task<List<Enrollment>> GetByStudentIdAsync(int studentId);
        Task AddAsync(Enrollment enrollment);
        Task UpdateGradeAsync(int enrollmentId, float grade);
        Task DeleteAsync(int enrollmentId);
    }
}
