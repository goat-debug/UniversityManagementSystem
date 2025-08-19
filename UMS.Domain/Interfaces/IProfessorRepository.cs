using System.Collections.Generic;
using System.Threading.Tasks;
using UMS.Domain.Entities;

namespace UMS.Domain.Interfaces
{
    public interface IProfessorRepository
    {
        Task<Professor> GetByIdAsync(int id);
        Task<List<Professor>> GetAllAsync();
        Task AddAsync(Professor professor);
        Task UpdateAsync(Professor professor);
        Task DeleteAsync(int id);
    }
}
