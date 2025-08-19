using System.Collections.Generic;
using System.Threading.Tasks;
using UMS.Application.DTOs;
using UMS.Application.Services.Interfaces;
using UMS.Domain.Entities;
using UMS.Domain.Interfaces;

namespace UMS.Application.Services.Implementations
{
    public class ProfessorService : IProfessorService
    {
        private readonly IProfessorRepository _repository;

        public ProfessorService(IProfessorRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ProfessorDto>> GetAllAsync()
        {
            var items = await _repository.GetAllAsync();
            return items.ConvertAll(p => new ProfessorDto
            {
                Id = p.Id,
                FirstName = p.FirstName,
                LastName = p.LastName,
                Email = p.Email
            });
        }

        public async Task<ProfessorDto> GetByIdAsync(int id)
        {
            var p = await _repository.GetByIdAsync(id);
            return new ProfessorDto
            {
                Id = p.Id,
                FirstName = p.FirstName,
                LastName = p.LastName,
                Email = p.Email
            };
        }

        public async Task AddAsync(ProfessorDto dto)
        {
            var p = new Professor
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email
            };
            await _repository.AddAsync(p);
        }

        public async Task UpdateAsync(ProfessorDto dto)
        {
            var p = new Professor
            {
                Id = dto.Id,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email
            };
            await _repository.UpdateAsync(p);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
