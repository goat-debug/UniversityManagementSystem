using Xunit;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using UMS.Application.Services.Implementations;
using UMS.Domain.Entities;
using UMS.Domain.Interfaces;

namespace UMS.Tests.Application
{
    public class EnrollmentServiceTests
    {
        [Fact]
        public async Task UpdateGradeAsync_ShouldUpdateGrade()
        {
            var mockRepo = new Mock<IEnrollmentRepository>();
            var mockStudent = new Mock<IStudentRepository>();
            var mockCourse = new Mock<ICourseRepository>();

            var service = new EnrollmentService(mockRepo.Object, mockStudent.Object, mockCourse.Object);

            await service.UpdateGradeAsync(1, 17.5f);

            mockRepo.Verify(r => r.UpdateGradeAsync(1, 17.5f), Times.Once);
        }
    }
}
