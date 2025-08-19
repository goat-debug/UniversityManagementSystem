using System.Collections.Generic;
using System.Threading.Tasks;
using UMS.Application.DTOs;

namespace UMS.Application.Services.Interfaces
{
    public interface IStudentService
    {
        Task<List<StudentDto>> GetAllAsync();
        Task<StudentDto> GetByIdAsync(int id);
        Task AddAsync(StudentDto dto);
        Task UpdateAsync(StudentDto dto);
        Task DeleteAsync(int id);
    }
}
