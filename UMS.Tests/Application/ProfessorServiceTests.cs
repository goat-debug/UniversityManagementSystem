using Xunit;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using UMS.Application.Services.Implementations;
using UMS.Domain.Interfaces;
using UMS.Domain.Entities;

namespace UMS.Tests.Application
{
    public class ProfessorServiceTests
    {
        [Fact]
        public async Task GetByIdAsync_ShouldReturnCorrectProfessor()
        {
            var mockRepo = new Mock<IProfessorRepository>();
            mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Professor
            {
                Id = 1,
                FirstName = "Mehdi",
                LastName = "Kiani",
                Email = "mehdi@uni.com"
            });

            var service = new ProfessorService(mockRepo.Object);
            var result = await service.GetByIdAsync(1);

            Assert.Equal("Mehdi", result.FirstName);
        }
    }
}
