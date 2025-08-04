using FreelancerAPI.Application.Services;
using FreelancerAPI.Domain.Interfaces;
using FreelancerAPI.Models;
using Moq;
using Xunit;

namespace FreelancerAPI.Tests
{
    public class FreelancerServiceTests
    {
        private readonly Mock<IFreelancerRepository> _mockRepo;
        private readonly FreelancerService _service;

        public FreelancerServiceTests()
        {
            _mockRepo = new Mock<IFreelancerRepository>();
            _service = new FreelancerService(_mockRepo.Object);
        }

        [Fact]
        public async Task SearchFreelancers_WithNameAndEmail_ReturnsMatchingFreelancers()
        {
            // Arrange
            var expectedFreelancers = new List<Freelancer>
            {
                new Freelancer
                {
                    Id = 1,
                    Name = "John Doe",
                    Email = "john@example.com",
                    Skills = "C#, .NET",
                    HourlyRate = 50.0m,
                    PhoneNumber = "1234567890",
                    Location = "New York",
                    ProfileDescription = "Experienced .NET developer"
                },
                new Freelancer
                {
                    Id = 2,
                    Name = "Jane Doe",
                    Email = "jane@example.com",
                    Skills = "JavaScript, React",
                    HourlyRate = 45.0m,
                    PhoneNumber = "0987654321",
                    Location = "San Francisco",
                    ProfileDescription = "Frontend specialist"
                }
            };

            _mockRepo.Setup(repo => repo.SearchAsync(It.IsAny<string>(), It.IsAny<string>()))
                     .ReturnsAsync(expectedFreelancers);

            // Act
            var result = await _service.SearchFreelancersAsync("Doe", "example.com");

            // Assert
            Assert.Equal(expectedFreelancers, result);
            _mockRepo.Verify(repo => repo.SearchAsync("Doe", "example.com"), Times.Once);
        }

        [Fact]
        public async Task CreateFreelancer_SetsRegisteredDateAndReturnsCreatedFreelancer()
        {
            // Arrange
            var freelancer = new Freelancer
            {
                Name = "John Doe",
                Email = "john@example.com",
                Skills = "C#, .NET",
                HourlyRate = 50.0m,
                PhoneNumber = "1234567890",
                Location = "New York",
                ProfileDescription = "Experienced .NET developer"
            };

            _mockRepo.Setup(repo => repo.AddAsync(It.IsAny<Freelancer>()))
                     .ReturnsAsync((Freelancer f) => f);

            // Act
            var result = await _service.CreateFreelancerAsync(freelancer);

            // Assert
            Assert.NotEqual(default, result.RegisteredDate);
            Assert.Equal(freelancer.Name, result.Name);
            Assert.Equal(freelancer.Email, result.Email);
            _mockRepo.Verify(repo => repo.AddAsync(It.IsAny<Freelancer>()), Times.Once);
        }

        [Fact]
        public async Task UpdateFreelancer_WithNonExistingId_ThrowsKeyNotFoundException()
        {
            // Arrange
            var freelancer = new Freelancer
            {
                Id = 1,
                Name = "John Doe",
                Email = "john@example.com",
                Skills = "C#, .NET",
                HourlyRate = 50.0m,
                PhoneNumber = "1234567890",
                Location = "New York",
                ProfileDescription = "Experienced .NET developer"
            };
            _mockRepo.Setup(repo => repo.ExistsAsync(1)).ReturnsAsync(false);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _service.UpdateFreelancerAsync(1, freelancer));
        }
    }
}