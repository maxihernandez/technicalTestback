using AutoMapper;
using technical_tests_backend_ssr.DTOs;
using technical_tests_backend_ssr.Models;
using technical_tests_backend_ssr.Repositories.Interfaces;
using technical_tests_backend_ssr.Services.Interfaces;

namespace technical_tests_backend_ssr.Services
{
    public class OrderDetailService : IOrderDetailService
    {
        private readonly IOrderDetailRepository _orderDetailRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public OrderDetailService(
            IOrderDetailRepository orderDetailRepository,
            IOrderRepository orderRepository,
            IProductRepository productRepository,
            IMapper mapper)
        {
            _orderDetailRepository = orderDetailRepository;
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<OrderDetailDto>> GetAllOrderDetailsAsync()
        {
            var orderDetails = await _orderDetailRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<OrderDetailDto>>(orderDetails);
        }

        public async Task<OrderDetailDto?> GetOrderDetailByIdAsync(int id)
        {
            var orderDetail = await _orderDetailRepository.GetByIdAsync(id);
            return orderDetail == null ? null : _mapper.Map<OrderDetailDto>(orderDetail);
        }

        public async Task<IEnumerable<OrderDetailDto>> GetOrderDetailsByOrderIdAsync(int orderId)
        {
            var orderDetails = await _orderDetailRepository.GetByOrderIdAsync(orderId);
            return _mapper.Map<IEnumerable<OrderDetailDto>>(orderDetails);
        }

        public async Task<IEnumerable<OrderDetailDto>> GetOrderDetailsByProductIdAsync(int productId)
        {
            var orderDetails = await _orderDetailRepository.GetByProductIdAsync(productId);
            return _mapper.Map<IEnumerable<OrderDetailDto>>(orderDetails);
        }

        public async Task<OrderDetailDto> AddOrderDetailAsync(int orderId, CreateOrderDetailDto orderDetailDto)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order == null)
            {
                throw new KeyNotFoundException($"Order with ID {orderId} not found");
            }

            var product = await _productRepository.GetByIdAsync(orderDetailDto.ProductId);
            if (product == null)
            {
                throw new KeyNotFoundException($"Product with ID {orderDetailDto.ProductId} not found");
            }

            if (product.Stock < orderDetailDto.Quantity)
            {
                throw new InvalidOperationException($"Not enough stock for product {product.Name}");
            }

            var orderDetail = new OrderDetail
            {
                OrderId = orderId,
                ProductId = orderDetailDto.ProductId,
                Quantity = orderDetailDto.Quantity,
                UnitPrice = product.Price
            };

            var createdOrderDetail = await _orderDetailRepository.AddAsync(orderDetail);

            // Actualizar el stock del producto
            product.Stock -= orderDetailDto.Quantity;
            await _productRepository.UpdateAsync(product);

            // Actualizar el monto total de la orden
            order.TotalAmount += (product.Price * orderDetailDto.Quantity);
            await _orderRepository.UpdateAsync(order);

            return _mapper.Map<OrderDetailDto>(createdOrderDetail);
        }

        public async Task UpdateOrderDetailAsync(int id, UpdateOrderDetailDto orderDetailDto)
        {
            var orderDetail = await _orderDetailRepository.GetByIdAsync(id);
            if (orderDetail == null)
            {
                throw new KeyNotFoundException($"OrderDetail with ID {id} not found");
            }

            var product = await _productRepository.GetByIdAsync(orderDetail.ProductId);
            if (product == null)
            {
                throw new KeyNotFoundException($"Product with ID {orderDetail.ProductId} not found");
            }

            var order = await _orderRepository.GetByIdAsync(orderDetail.OrderId);
            if (order == null)
            {
                throw new KeyNotFoundException($"Order with ID {orderDetail.OrderId} not found");
            }

            // Calcular diferencia de stock
            int quantityDifference = orderDetailDto.Quantity - orderDetail.Quantity;
            
            // Verificar stock suficiente si se aumenta la cantidad
            if (quantityDifference > 0 && product.Stock < quantityDifference)
            {
                throw new InvalidOperationException($"Not enough stock for product {product.Name}");
            }

            // Actualizar el monto total de la orden
            order.TotalAmount -= (orderDetail.UnitPrice * orderDetail.Quantity);
            order.TotalAmount += (orderDetail.UnitPrice * orderDetailDto.Quantity);
            await _orderRepository.UpdateAsync(order);

            // Actualizar el stock del producto
            product.Stock -= quantityDifference;
            await _productRepository.UpdateAsync(product);

            // Actualizar detalle de orden
            orderDetail.Quantity = orderDetailDto.Quantity;
            await _orderDetailRepository.UpdateAsync(orderDetail);
        }

        public async Task DeleteOrderDetailAsync(int id)
        {
            var orderDetail = await _orderDetailRepository.GetByIdAsync(id);
            if (orderDetail == null)
            {
                throw new KeyNotFoundException($"OrderDetail with ID {id} not found");
            }

            var product = await _productRepository.GetByIdAsync(orderDetail.ProductId);
            if (product != null)
            {
                // Restaurar stock
                product.Stock += orderDetail.Quantity;
                await _productRepository.UpdateAsync(product);
            }

            var order = await _orderRepository.GetByIdAsync(orderDetail.OrderId);
            if (order != null)
            {
                // Actualizar monto total
                order.TotalAmount -= (orderDetail.UnitPrice * orderDetail.Quantity);
                await _orderRepository.UpdateAsync(order);
            }

            await _orderDetailRepository.DeleteAsync(id);
        }
    }
}