using AutoMapper;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using technical_tests_backend_ssr.DTOs;
using technical_tests_backend_ssr.Models;
using technical_tests_backend_ssr.Repositories.Interfaces;
using technical_tests_backend_ssr.Services;
using Xunit;

namespace technical_tests_backend_ssr.UnitTests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _mockProductRepo;
        private readonly Mock<ICategoryRepository> _mockCategoryRepo;
        private readonly Mock<IMapper> _mockMapper;
        private readonly ProductService _productService;
        
        public ProductServiceTests()
        {
            _mockProductRepo = new Mock<IProductRepository>();
            _mockCategoryRepo = new Mock<ICategoryRepository>();
            _mockMapper = new Mock<IMapper>();
            _productService = new ProductService(_mockProductRepo.Object, _mockCategoryRepo.Object, _mockMapper.Object);
        }
        
        [Fact]
        public async Task GetAllProductsAsync_ReturnsAllProducts()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Product 1", Price = 100, Stock = 10 },
                new Product { Id = 2, Name = "Product 2", Price = 200, Stock = 20 }
            };
            
            var productDtos = new List<ProductDto>
            {
                new ProductDto { Id = 1, Name = "Product 1", Price = 100, Stock = 10 },
                new ProductDto { Id = 2, Name = "Product 2", Price = 200, Stock = 20 }
            };
            
            _mockProductRepo.Setup(repo => repo.GetAllAsync()).ReturnsAsync(products);
            _mockMapper.Setup(mapper => mapper.Map<IEnumerable<ProductDto>>(products)).Returns(productDtos);
            
            // Act
            var result = await _productService.GetAllProductsAsync();
            
            // Assert
            Assert.Equal(2, result.Count());
            _mockProductRepo.Verify(repo => repo.GetAllAsync(), Times.Once);
        }
        
        [Fact]
        public async Task GetProductByIdAsync_ReturnsProduct_WhenProductExists()
        {
            // Arrange
            var product = new Product { Id = 1, Name = "Test Product", Price = 100, Stock = 10 };
            var productDto = new ProductDto { Id = 1, Name = "Test Product", Price = 100, Stock = 10 };
            
            _mockProductRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(product);
            _mockMapper.Setup(mapper => mapper.Map<ProductDto>(product)).Returns(productDto);
            
            // Act
            var result = await _productService.GetProductByIdAsync(1);
            
            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Product", result.Name);
            _mockProductRepo.Verify(repo => repo.GetByIdAsync(1), Times.Once);
        }
        
        [Fact]
        public async Task GetProductByIdAsync_ReturnsNull_WhenProductDoesNotExist()
        {
            // Arrange
            _mockProductRepo.Setup(repo => repo.GetByIdAsync(99)).ReturnsAsync((Product)null);
            
            // Act
            var result = await _productService.GetProductByIdAsync(99);
            
            // Assert
            Assert.Null(result);
            _mockProductRepo.Verify(repo => repo.GetByIdAsync(99), Times.Once);
        }
        
        [Fact]
        public async Task CreateProductAsync_ThrowsException_WhenCategoryDoesNotExist()
        {
            // Arrange
            var createProductDto = new CreateProductDto 
            { 
                Name = "New Product", 
                Price = 100, 
                Stock = 10, 
                CategoryId = 999 
            };
            
            _mockCategoryRepo.Setup(repo => repo.ExistsAsync(999)).ReturnsAsync(false);
            
            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => 
                _productService.CreateProductAsync(createProductDto));
            
            _mockCategoryRepo.Verify(repo => repo.ExistsAsync(999), Times.Once);
        }
        
        [Fact]
        public async Task CreateProductAsync_AddsProduct_WhenCategoryExists()
        {
            // Arrange
            var createProductDto = new CreateProductDto
            {
                Name = "New Product",
                Price = 100,
                Stock = 10,
                CategoryId = 1
            };
            
            var product = new Product
            {
                Name = "New Product",
                Price = 100,
                Stock = 10,
                CategoryId = 1
            };
            
            var createdProduct = new Product
            {
                Id = 1,
                Name = "New Product",
                Price = 100,
                Stock = 10,
                CategoryId = 1,
                CreatedAt = DateTime.Now
            };
            
            var productDto = new ProductDto
            {
                Id = 1,
                Name = "New Product",
                Price = 100,
                Stock = 10,
                CategoryId = 1
            };
            
            _mockCategoryRepo.Setup(repo => repo.ExistsAsync(1)).ReturnsAsync(true);
            _mockMapper.Setup(mapper => mapper.Map<Product>(createProductDto)).Returns(product);
            _mockProductRepo.Setup(repo => repo.AddAsync(It.IsAny<Product>())).ReturnsAsync(createdProduct);
            _mockMapper.Setup(mapper => mapper.Map<ProductDto>(createdProduct)).Returns(productDto);
            
            // Act
            var result = await _productService.CreateProductAsync(createProductDto);
            
            // Assert
            Assert.Equal("New Product", result.Name);
            _mockCategoryRepo.Verify(repo => repo.ExistsAsync(1), Times.Once);
            _mockProductRepo.Verify(repo => repo.AddAsync(It.IsAny<Product>()), Times.Once);
        }
    }
}