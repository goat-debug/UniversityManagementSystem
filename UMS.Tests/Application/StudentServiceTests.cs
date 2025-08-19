using Xunit;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using UMS.Application.Services.Implementations;
using UMS.Domain.Interfaces;
using UMS.Domain.Entities;
using UMS.Application.DTOs;

namespace UMS.Tests.Application
{
    public class StudentServiceTests
    {
        [Fact]
        public async Task GetAllAsync_ShouldReturnAllStudents()
        {
            var mockRepo = new Mock<IStudentRepository>();
            mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Student>
            {
                new Student { Id = 1, FirstName = "Ali", LastName = "Rezaei", StudentNumber = "1001", Major = "CS" }
            });

            var service = new StudentService(mockRepo.Object);
            var result = await service.GetAllAsync();

            Assert.Single(result);
            Assert.Equal("Ali", result[0].FirstName);
        }
    }
}
