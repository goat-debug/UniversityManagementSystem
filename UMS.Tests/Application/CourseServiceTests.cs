using Xunit;
using Moq;
using System.Threading.Tasks;
using System.Collections.Generic;
using UMS.Application.Services.Implementations;
using UMS.Domain.Entities;
using UMS.Domain.Interfaces;

namespace UMS.Tests.Application
{
    public class CourseServiceTests
    {
        [Fact]
        public async Task AddAsync_ShouldCallRepository()
        {
            var mockCourseRepo = new Mock<ICourseRepository>();
            var mockProfRepo = new Mock<IProfessorRepository>();
            var service = new CourseService(mockCourseRepo.Object, mockProfRepo.Object);

            var dto = new UMS.Application.DTOs.CourseDto
            {
                Title = "ASP.NET",
                Units = 3,
                ProfessorId = 1
            };

            await service.AddAsync(dto);

            mockCourseRepo.Verify(r => r.AddAsync(It.IsAny<Course>()), Times.Once);
        }
    }
}
