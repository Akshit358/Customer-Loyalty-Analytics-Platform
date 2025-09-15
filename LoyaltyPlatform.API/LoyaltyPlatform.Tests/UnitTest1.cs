using Microsoft.EntityFrameworkCore;
using LoyaltyPlatform.API.Data;
using LoyaltyPlatform.API.Models.Entities;
using LoyaltyPlatform.API.Services;
using LoyaltyPlatform.API.Models.DTOs;
using AutoMapper;
using Moq;
using Microsoft.Extensions.Logging;

namespace LoyaltyPlatform.Tests
{
    public class MemberServiceTests
    {
        private LoyaltyDbContext _context;
        private MemberService _memberService;
        private Mock<IMapper> _mockMapper;
        private Mock<ILogger<MemberService>> _mockLogger;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<LoyaltyDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new LoyaltyDbContext(options);
            _mockMapper = new Mock<IMapper>();
            _mockLogger = new Mock<ILogger<MemberService>>();

            _memberService = new MemberService(_context, _mockMapper.Object, _mockLogger.Object);

            // Seed test data
            SeedTestData();
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        private void SeedTestData()
        {
            var tiers = new List<Tier>
            {
                new Tier { Id = 1, Name = "Bronze", MinimumPoints = 0, Multiplier = 1.0m },
                new Tier { Id = 2, Name = "Silver", MinimumPoints = 1000, Multiplier = 1.2m },
                new Tier { Id = 3, Name = "Gold", MinimumPoints = 5000, Multiplier = 1.5m }
            };

            _context.Tiers.AddRange(tiers);
            _context.SaveChanges();
        }

        [Test]
        public async Task RegisterMember_WithValidData_ShouldCreateMember()
        {
            // Arrange
            var registrationDto = new MemberRegistrationDto
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john@example.com",
                Phone = "+1234567890"
            };

            var expectedMember = new Member
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe",
                Email = "john@example.com",
                Phone = "+1234567890",
                CurrentTier = "Bronze",
                TotalPoints = 0,
                IsActive = true
            };

            _mockMapper.Setup(m => m.Map<Member>(registrationDto))
                      .Returns(expectedMember);

            // Act
            var result = await _memberService.RegisterMemberAsync(registrationDto);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.FirstName, Is.EqualTo("John"));
            Assert.That(result.LastName, Is.EqualTo("Doe"));
            Assert.That(result.Email, Is.EqualTo("john@example.com"));
            Assert.That(result.CurrentTier, Is.EqualTo("Bronze"));
        }

        [Test]
        public async Task RegisterMember_WithDuplicateEmail_ShouldThrowException()
        {
            // Arrange
            var existingMember = new Member
            {
                FirstName = "Existing",
                LastName = "User",
                Email = "existing@example.com",
                CurrentTier = "Bronze",
                TotalPoints = 0,
                IsActive = true
            };

            _context.Members.Add(existingMember);
            await _context.SaveChangesAsync();

            var registrationDto = new MemberRegistrationDto
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "existing@example.com"
            };

            // Act & Assert
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _memberService.RegisterMemberAsync(registrationDto));
            
            Assert.That(ex.Message, Is.EqualTo("A member with this email already exists."));
        }
    }
}
