using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using technical_tests_backend_ssr.Domain;
using technical_tests_backend_ssr.Models;
using technical_tests_backend_ssr.Repositories;
using Xunit;

namespace technical_tests_backend_ssr.UnitTests.Repositories
{
    public class GenericRepositoryTests
    {
        private readonly DbContextOptions<TechnicalTestDbContext> _options;
        private readonly TechnicalTestDbContext _context;
        private readonly GenericRepository<Category> _repository;
        
        public GenericRepositoryTests()
        {
            _options = new DbContextOptionsBuilder<TechnicalTestDbContext>()
                .UseInMemoryDatabase(databaseName: $"GenericDb_{Guid.NewGuid()}")
                .Options;
                
            _context = new TechnicalTestDbContext(_options);
            _repository = new GenericRepository<Category>(_context);
            
            SeedDatabase();
        }
        
        private void SeedDatabase()
        {
            _context.Database.EnsureDeleted();
            _context.Database.EnsureCreated();
            
            var categories = new[]
            {
                new Category { Id = 1, Name = "Electrónicos", Description = "Categoría de productos electrónicos" },
                new Category { Id = 2, Name = "Ropa", Description = "Categoría de ropa" },
                new Category { Id = 3, Name = "Hogar", Description = "Categoría de productos para el hogar" }
            };
            
            _context.Categories.AddRange(categories);
            _context.SaveChanges();
        }
        
        [Fact]
        public async Task ExistsAsync_ReturnsTrue_WhenEntityExists()
        {
            // Act
            var exists = await _repository.ExistsAsync(2);
            
            // Assert
            Assert.True(exists);
        }
        
        [Fact]
        public async Task ExistsAsync_ReturnsFalse_WhenEntityDoesNotExist()
        {
            // Act
            var exists = await _repository.ExistsAsync(99);
            
            // Assert
            Assert.False(exists);
        }
        
        [Fact]
        public async Task UpdateAsync_UpdatesEntity()
        {
            // Arrange
            var category = await _repository.GetByIdAsync(3);
            category.Name = "Hogar y Jardín";
            category.Description = "Productos para hogar y jardín";
            
            // Act
            await _repository.UpdateAsync(category);
            var updatedCategory = await _repository.GetByIdAsync(3);
            
            // Assert
            Assert.Equal("Hogar y Jardín", updatedCategory.Name);
            Assert.Equal("Productos para hogar y jardín", updatedCategory.Description);
        }
    }
}