using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using technical_tests_backend_ssr.Domain;
using technical_tests_backend_ssr.Models;
using technical_tests_backend_ssr.Repositories;
using Xunit;

namespace technical_tests_backend_ssr.UnitTests.Repositories
{
    public class ProductRepositoryTests
    {
        private readonly DbContextOptions<TechnicalTestDbContext> _options;
        private readonly TechnicalTestDbContext _context;
        private readonly ProductRepository _repository;
        
        public ProductRepositoryTests()
        {
            _options = new DbContextOptionsBuilder<TechnicalTestDbContext>()
                .UseInMemoryDatabase(databaseName: $"ProductDb_{Guid.NewGuid()}")
                .Options;
                
            _context = new TechnicalTestDbContext(_options);
            _repository = new ProductRepository(_context);
            
            SeedDatabase();
        }
        
        private void SeedDatabase()
        {
            _context.Database.EnsureDeleted();
            _context.Database.EnsureCreated();
            
            var category1 = new Category 
            { 
                Id = 1, 
                Name = "Electrónicos", 
                Description = "Productos electrónicos" 
            };
            
            var category2 = new Category 
            { 
                Id = 2, 
                Name = "Ropa", 
                Description = "Productos de ropa" 
            };
            
            _context.Categories.AddRange(category1, category2);
            _context.SaveChanges();
            
            var products = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    Name = "Laptop",
                    Description = "Laptop de última generación",
                    Price = 1000,
                    Stock = 10,
                    CreatedAt = DateTime.Now.AddDays(-10),
                    CategoryId = 1
                },
                new Product
                {
                    Id = 2,
                    Name = "Smartphone",
                    Description = "Smartphone de última generación",
                    Price = 500,
                    Stock = 5,
                    CreatedAt = DateTime.Now.AddDays(-5),
                    CategoryId = 1
                },
                new Product
                {
                    Id = 3,
                    Name = "Camiseta",
                    Description = "Camiseta de algodón",
                    Price = 25,
                    Stock = 50,
                    CreatedAt = DateTime.Now.AddDays(-2),
                    CategoryId = 2
                }
            };
            
            _context.Products.AddRange(products);
            _context.SaveChanges();
        }
        
        [Fact]
        public async Task GetAllAsync_ReturnsAllProducts()
        {
            // Act
            var products = await _repository.GetAllAsync();
            
            // Assert
            Assert.Equal(3, products.Count());
        }
        
        [Fact]
        public async Task GetByIdAsync_ReturnsProduct_WhenProductExists()
        {
            // Act
            var product = await _repository.GetByIdAsync(2);
            
            // Assert
            Assert.NotNull(product);
            Assert.Equal("Smartphone", product.Name);
        }
        
        [Fact]
        public async Task GetByIdAsync_ReturnsNull_WhenProductDoesNotExist()
        {
            // Act
            var product = await _repository.GetByIdAsync(99);
            
            // Assert
            Assert.Null(product);
        }
        
        [Fact]
        public async Task AddAsync_AddsProductToDatabase()
        {
            // Arrange
            var newProduct = new Product
            {
                Name = "Tablet",
                Description = "Tablet de 10 pulgadas",
                Price = 300,
                Stock = 8,
                CreatedAt = DateTime.Now,
                CategoryId = 1
            };
            
            // Act
            var result = await _repository.AddAsync(newProduct);
            var products = await _repository.GetAllAsync();
            
            // Assert
            Assert.Equal(4, products.Count());
            Assert.Equal("Tablet", result.Name);
        }
        
        [Fact]
        public async Task GetProductsByCategoryAsync_ReturnsProductsOfSpecificCategory()
        {
            // Act
            var electronicsProducts = await _repository.GetProductsByCategoryAsync(1);
            var clothingProducts = await _repository.GetProductsByCategoryAsync(2);
            
            // Assert
            Assert.Equal(2, electronicsProducts.Count());
            Assert.Single(clothingProducts);
        }
        
        [Fact]
        public async Task GetProductsWithLowStockAsync_ReturnsProductsBelowThreshold()
        {
            // Act
            var lowStockProducts = await _repository.GetProductsWithLowStockAsync(10);
            
            // Assert
            Assert.Equal(2, lowStockProducts.Count());
            Assert.All(lowStockProducts, p => Assert.True(p.Stock <= 10));
        }
    }
}