using System.Collections.Generic;
using System.Threading.Tasks;
using UMS.Application.DTOs;
using UMS.Application.Services.Interfaces;
using UMS.Domain.Entities;
using UMS.Domain.Interfaces;

namespace UMS.Application.Services.Implementations
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;

        public StudentService(IStudentRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<StudentDto>> GetAllAsync()
        {
            var students = await _repository.GetAllAsync();
            return students.ConvertAll(s => new StudentDto
            {
                Id = s.Id,
                FirstName = s.FirstName,
                LastName = s.LastName,
                StudentNumber = s.StudentNumber,
                Major = s.Major
            });
        }

        public async Task<StudentDto> GetByIdAsync(int id)
        {
            var s = await _repository.GetByIdAsync(id);
            return new StudentDto
            {
                Id = s.Id,
                FirstName = s.FirstName,
                LastName = s.LastName,
                StudentNumber = s.StudentNumber,
                Major = s.Major
            };
        }

        public async Task AddAsync(StudentDto dto)
        {
            var student = new Student
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                StudentNumber = dto.StudentNumber,
                Major = dto.Major
            };
            await _repository.AddAsync(student);
        }

        public async Task UpdateAsync(StudentDto dto)
        {
            var student = new Student
            {
                Id = dto.Id,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                StudentNumber = dto.StudentNumber,
                Major = dto.Major
            };
            await _repository.UpdateAsync(student);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
