using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using technical_tests_backend_ssr.Domain;
using technical_tests_backend_ssr.DTOs;
using technical_tests_backend_ssr.Models;
using technical_tests_backend_ssr.Repositories.Interfaces;
using technical_tests_backend_ssr.Services;
using Xunit;

namespace technical_tests_backend_ssr.UnitTests.Services
{
    public class OrderServiceTests
    {
        private readonly Mock<IOrderRepository> _mockOrderRepo;
        private readonly Mock<IUserRepository> _mockUserRepo;
        private readonly Mock<IProductRepository> _mockProductRepo;
        private readonly Mock<TechnicalTestDbContext> _mockContext;
        private readonly Mock<IMapper> _mockMapper;
        private readonly OrderService _orderService;
        
        public OrderServiceTests()
        {
            _mockOrderRepo = new Mock<IOrderRepository>();
            _mockUserRepo = new Mock<IUserRepository>();
            _mockProductRepo = new Mock<IProductRepository>();
            _mockContext = new Mock<TechnicalTestDbContext>(new DbContextOptions<TechnicalTestDbContext>());
            _mockMapper = new Mock<IMapper>();
            
            _orderService = new OrderService(
                _mockOrderRepo.Object,
                _mockUserRepo.Object,
                _mockProductRepo.Object,
                _mockContext.Object,
                _mockMapper.Object);
        }
        
        [Fact]
        public async Task CreateOrderAsync_ThrowsException_WhenUserDoesNotExist()
        {
            // Arrange
            var createOrderDto = new CreateOrderDto
            {
                UserId = 999,
                ShippingAddress = "Calle Falsa 123",
                OrderDetails = new List<CreateOrderDetailDto>()
            };
            
            _mockUserRepo.Setup(repo => repo.ExistsAsync(999)).ReturnsAsync(false);
            
            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => 
                _orderService.CreateOrderAsync(createOrderDto));
            
            _mockUserRepo.Verify(repo => repo.ExistsAsync(999), Times.Once);
        }
        
        [Fact]
        public async Task CreateOrderAsync_ThrowsException_WhenProductDoesNotExist()
        {
            // Arrange
            var createOrderDto = new CreateOrderDto
            {
                UserId = 1,
                ShippingAddress = "Calle Falsa 123",
                OrderDetails = new List<CreateOrderDetailDto>
                {
                    new CreateOrderDetailDto { ProductId = 999, Quantity = 2 }
                }
            };
            
            _mockUserRepo.Setup(repo => repo.ExistsAsync(1)).ReturnsAsync(true);
            _mockProductRepo.Setup(repo => repo.GetByIdAsync(999)).ReturnsAsync((Product)null);
            
            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => 
                _orderService.CreateOrderAsync(createOrderDto));
            
            _mockUserRepo.Verify(repo => repo.ExistsAsync(1), Times.Once);
            _mockProductRepo.Verify(repo => repo.GetByIdAsync(999), Times.Once);
        }
        
        [Fact]
        public async Task CreateOrderAsync_ThrowsException_WhenInsufficientStock()
        {
            // Arrange
            var createOrderDto = new CreateOrderDto
            {
                UserId = 1,
                ShippingAddress = "Calle Falsa 123",
                OrderDetails = new List<CreateOrderDetailDto>
                {
                    new CreateOrderDetailDto { ProductId = 1, Quantity = 20 }
                }
            };
            
            var product = new Product
            {
                Id = 1,
                Name = "Producto Prueba",
                Stock = 10,
                Price = 100
            };
            
            _mockUserRepo.Setup(repo => repo.ExistsAsync(1)).ReturnsAsync(true);
            _mockProductRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(product);
            
            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => 
                _orderService.CreateOrderAsync(createOrderDto));
            
            _mockUserRepo.Verify(repo => repo.ExistsAsync(1), Times.Once);
            _mockProductRepo.Verify(repo => repo.GetByIdAsync(1), Times.Once);
        }
    }
}