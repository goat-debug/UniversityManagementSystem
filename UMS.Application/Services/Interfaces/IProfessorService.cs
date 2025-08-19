using System.Collections.Generic;
using System.Threading.Tasks;
using UMS.Application.DTOs;

namespace UMS.Application.Services.Interfaces
{
    public interface IProfessorService
    {
        Task<List<ProfessorDto>> GetAllAsync();
        Task<ProfessorDto> GetByIdAsync(int id);
        Task AddAsync(ProfessorDto dto);
        Task UpdateAsync(ProfessorDto dto);
        Task DeleteAsync(int id);
    }
}
