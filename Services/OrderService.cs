using AutoMapper;
using technical_tests_backend_ssr.DTOs;
using technical_tests_backend_ssr.Models;
using technical_tests_backend_ssr.Repositories.Interfaces;
using technical_tests_backend_ssr.Services.Interfaces;
using technical_tests_backend_ssr.Domain;

namespace technical_tests_backend_ssr.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IUserRepository _userRepository;
        private readonly IProductRepository _productRepository;
        private readonly TechnicalTestDbContext _context;
        private readonly IMapper _mapper;

        public OrderService(
            IOrderRepository orderRepository,
            IUserRepository userRepository,
            IProductRepository productRepository,
            TechnicalTestDbContext context,
            IMapper mapper)
        {
            _orderRepository = orderRepository;
            _userRepository = userRepository;
            _productRepository = productRepository;
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
        {
            var orders = await _orderRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }

        public async Task<OrderDto?> GetOrderByIdAsync(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            return order == null ? null : _mapper.Map<OrderDto>(order);
        }

        public async Task<OrderDto?> GetOrderWithDetailsAsync(int id)
        {
            var order = await _orderRepository.GetOrderWithDetailsAsync(id);
            return order == null ? null : _mapper.Map<OrderDto>(order);
        }

        public async Task<OrderDto> CreateOrderAsync(CreateOrderDto orderDto)
        {
            // Verificar si el usuario existe
            var userExists = await _userRepository.ExistsAsync(orderDto.UserId);
            if (!userExists)
            {
                throw new KeyNotFoundException($"User with ID {orderDto.UserId} not found");
            }

            // Calcular el monto total y verificar stock
            decimal totalAmount = 0;
            foreach (var detail in orderDto.OrderDetails)
            {
                var product = await _productRepository.GetByIdAsync(detail.ProductId);
                if (product == null)
                {
                    throw new KeyNotFoundException($"Product with ID {detail.ProductId} not found");
                }

                if (product.Stock < detail.Quantity)
                {
                    throw new InvalidOperationException($"Not enough stock for product {product.Name}");
                }

                totalAmount += product.Price * detail.Quantity;
            }

            // Crear la orden
            var order = new Order
            {
                OrderDate = DateTime.Now,
                ShippingAddress = orderDto.ShippingAddress,
                TotalAmount = totalAmount,
                Status = OrderStatus.Pending,
                UserId = orderDto.UserId
            };

            var createdOrder = await _orderRepository.AddAsync(order);

            // Agregar detalles y actualizar inventario
            foreach (var detailDto in orderDto.OrderDetails)
            {
                var product = await _productRepository.GetByIdAsync(detailDto.ProductId);
                
                var orderDetail = new OrderDetail
                {
                    OrderId = createdOrder.Id,
                    ProductId = detailDto.ProductId,
                    Quantity = detailDto.Quantity,
                    UnitPrice = product.Price
                };

                await _context.OrderDetails.AddAsync(orderDetail);
                
                // Actualizar stock
                product.Stock -= detailDto.Quantity;
                await _productRepository.UpdateAsync(product);
            }

            await _context.SaveChangesAsync();

            return await GetOrderWithDetailsAsync(createdOrder.Id);
        }

        public async Task UpdateOrderAsync(int id, UpdateOrderDto orderDto)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null)
            {
                throw new KeyNotFoundException($"Order with ID {id} not found");
            }

            order.ShippingAddress = orderDto.ShippingAddress;
            
            if (!string.IsNullOrEmpty(orderDto.Status) && Enum.TryParse<OrderStatus>(orderDto.Status, true, out var status))
            {
                order.Status = status;
            }

            await _orderRepository.UpdateAsync(order);
        }

        public async Task DeleteOrderAsync(int id)
        {
            var order = await _orderRepository.GetOrderWithDetailsAsync(id);
            if (order == null)
            {
                throw new KeyNotFoundException($"Order with ID {id} not found");
            }

            // Si queremos restaurar el stock al eliminar una orden
            if (order.OrderDetails != null)
            {
                foreach (var detail in order.OrderDetails)
                {
                    var product = await _productRepository.GetByIdAsync(detail.ProductId);
                    if (product != null)
                    {
                        product.Stock += detail.Quantity;
                        await _productRepository.UpdateAsync(product);
                    }
                }
            }

            await _orderRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<OrderDto>> GetOrdersByUserAsync(int userId)
        {
            var orders = await _orderRepository.GetOrdersByUserAsync(userId);
            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }

        public async Task<IEnumerable<OrderDto>> GetOrdersByStatusAsync(string status)
        {
            if (!Enum.TryParse<OrderStatus>(status, true, out var orderStatus))
            {
                throw new ArgumentException($"Invalid order status: {status}");
            }

            var orders = await _orderRepository.GetOrdersByStatusAsync(orderStatus);
            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }
    }
}