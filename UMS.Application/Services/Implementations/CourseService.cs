using System.Collections.Generic;
using System.Threading.Tasks;
using UMS.Application.DTOs;
using UMS.Application.Services.Interfaces;
using UMS.Domain.Entities;
using UMS.Domain.Interfaces;

namespace UMS.Application.Services.Implementations
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _repository;
        private readonly IProfessorRepository _professorRepository;

        public CourseService(ICourseRepository repository, IProfessorRepository professorRepository)
        {
            _repository = repository;
            _professorRepository = professorRepository;
        }

        public async Task<List<CourseDto>> GetAllAsync()
        {
            var items = await _repository.GetAllAsync();
            var result = new List<CourseDto>();

            foreach (var c in items)
            {
                var prof = await _professorRepository.GetByIdAsync(c.ProfessorId);
                result.Add(new CourseDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Units = c.Units,
                    ProfessorId = c.ProfessorId,
                    ProfessorName = $"{prof.FirstName} {prof.LastName}"
                });
            }

            return result;
        }

        public async Task<CourseDto> GetByIdAsync(int id)
        {
            var c = await _repository.GetByIdAsync(id);
            var prof = await _professorRepository.GetByIdAsync(c.ProfessorId);
            return new CourseDto
            {
                Id = c.Id,
                Title = c.Title,
                Units = c.Units,
                ProfessorId = c.ProfessorId,
                ProfessorName = $"{prof.FirstName} {prof.LastName}"
            };
        }

        public async Task AddAsync(CourseDto dto)
        {
            var c = new Course
            {
                Title = dto.Title,
                Units = dto.Units,
                ProfessorId = dto.ProfessorId
            };
            await _repository.AddAsync(c);
        }

        public async Task UpdateAsync(CourseDto dto)
        {
            var c = new Course
            {
                Id = dto.Id,
                Title = dto.Title,
                Units = dto.Units,
                ProfessorId = dto.ProfessorId
            };
            await _repository.UpdateAsync(c);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
