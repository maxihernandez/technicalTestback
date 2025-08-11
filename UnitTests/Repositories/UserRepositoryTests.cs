using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using technical_tests_backend_ssr.Domain;
using technical_tests_backend_ssr.Models;
using technical_tests_backend_ssr.Repositories;
using Xunit;

namespace technical_tests_backend_ssr.UnitTests.Repositories
{
    public class UserRepositoryTests
    {
        private readonly DbContextOptions<TechnicalTestDbContext> _options;
        private readonly TechnicalTestDbContext _context;
        private readonly UserRepository _repository;
        
        public UserRepositoryTests()
        {
            _options = new DbContextOptionsBuilder<TechnicalTestDbContext>()
                .UseInMemoryDatabase(databaseName: $"UserDb_{Guid.NewGuid()}")
                .Options;
                
            _context = new TechnicalTestDbContext(_options);
            _repository = new UserRepository(_context);
            
            SeedDatabase();
        }
        
        private void SeedDatabase()
        {
            _context.Database.EnsureDeleted();
            _context.Database.EnsureCreated();
            
            var users = new[]
            {
                new User
                {
                    Id = 1,
                    Name = "Juan Pérez",
                    Email = "juan@example.com",
                    Password = "password123",
                    CreatedAt = DateTime.Now.AddDays(-30),
                    Active = true
                },
                new User
                {
                    Id = 2,
                    Name = "María López",
                    Email = "maria@example.com",
                    Password = "password123",
                    CreatedAt = DateTime.Now.AddDays(-15),
                    Active = true
                },
                new User
                {
                    Id = 3,
                    Name = "Carlos Ruiz",
                    Email = "carlos@example.com",
                    Password = "password123",
                    CreatedAt = DateTime.Now.AddDays(-7),
                    Active = false
                }
            };
            
            _context.Users.AddRange(users);
            _context.SaveChanges();
        }
        
        [Fact]
        public async Task GetAllAsync_ReturnsAllUsers()
        {
            // Act
            var users = await _repository.GetAllAsync();
            
            // Assert
            Assert.Equal(3, users.Count());
        }
        
        [Fact]
        public async Task GetByIdAsync_ReturnsUser_WhenUserExists()
        {
            // Act
            var user = await _repository.GetByIdAsync(2);
            
            // Assert
            Assert.NotNull(user);
            Assert.Equal("María López", user.Name);
            Assert.Equal("maria@example.com", user.Email);
        }
        
        [Fact]
        public async Task GetByEmailAsync_ReturnsUser_WhenUserExists()
        {
            // Act
            var user = await _repository.GetByEmailAsync("juan@example.com");
            
            // Assert
            Assert.NotNull(user);
            Assert.Equal(1, user.Id);
            Assert.Equal("Juan Pérez", user.Name);
        }
        
        [Fact]
        public async Task GetByEmailAsync_ReturnsNull_WhenUserDoesNotExist()
        {
            // Act
            var user = await _repository.GetByEmailAsync("noexiste@example.com");
            
            // Assert
            Assert.Null(user);
        }
    }
}