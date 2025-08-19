using System.Collections.Generic;
using System.Threading.Tasks;
using UMS.Application.DTOs;

namespace UMS.Application.Services.Interfaces
{
    public interface IEnrollmentService
    {
        Task<List<EnrollmentDto>> GetByStudentIdAsync(int studentId);
        Task AddAsync(EnrollmentDto dto);
        Task UpdateGradeAsync(int enrollmentId, float grade);
        Task DeleteAsync(int enrollmentId);
    }
}
