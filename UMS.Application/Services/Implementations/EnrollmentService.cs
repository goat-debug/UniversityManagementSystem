using System.Collections.Generic;
using System.Threading.Tasks;
using UMS.Application.DTOs;
using UMS.Application.Services.Interfaces;
using UMS.Domain.Entities;
using UMS.Domain.Interfaces;

namespace UMS.Application.Services.Implementations
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepository _repository;
        private readonly IStudentRepository _studentRepository;
        private readonly ICourseRepository _courseRepository;

        public EnrollmentService(
            IEnrollmentRepository repository,
            IStudentRepository studentRepository,
            ICourseRepository courseRepository)
        {
            _repository = repository;
            _studentRepository = studentRepository;
            _courseRepository = courseRepository;
        }

        public async Task<List<EnrollmentDto>> GetByStudentIdAsync(int studentId)
        {
            var items = await _repository.GetByStudentIdAsync(studentId);
            var result = new List<EnrollmentDto>();

            foreach (var e in items)
            {
                var student = await _studentRepository.GetByIdAsync(e.StudentId);
                var course = await _courseRepository.GetByIdAsync(e.CourseId);

                result.Add(new EnrollmentDto
                {
                    Id = e.Id,
                    StudentId = e.StudentId,
                    CourseId = e.CourseId,
                    Grade = e.Grade,
                    StudentName = $"{student.FirstName} {student.LastName}",
                    CourseTitle = course.Title
                });
            }

            return result;
        }

        public async Task AddAsync(EnrollmentDto dto)
        {
            var e = new Enrollment
            {
                StudentId = dto.StudentId,
                CourseId = dto.CourseId,
                Grade = dto.Grade
            };
            await _repository.AddAsync(e);
        }

        public async Task UpdateGradeAsync(int enrollmentId, float grade)
        {
            await _repository.UpdateGradeAsync(enrollmentId, grade);
        }

        public async Task DeleteAsync(int enrollmentId)
        {
            await _repository.DeleteAsync(enrollmentId);
        }
    }
}
