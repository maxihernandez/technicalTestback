using Microsoft.AspNetCore.Mvc;
using technical_tests_backend_ssr.DTOs;
using technical_tests_backend_ssr.Services.Interfaces;

namespace technical_tests_backend_ssr.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderDetailsController : ControllerBase
    {
        private readonly IOrderDetailService _orderDetailService;
        private readonly ILogger<OrderDetailsController> _logger;

        public OrderDetailsController(
            IOrderDetailService orderDetailService,
            ILogger<OrderDetailsController> logger)
        {
            _orderDetailService = orderDetailService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDetailDto>>> GetAllOrderDetails()
        {
            var orderDetails = await _orderDetailService.GetAllOrderDetailsAsync();
            return Ok(orderDetails);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDetailDto>> GetOrderDetail(int id)
        {
            var orderDetail = await _orderDetailService.GetOrderDetailByIdAsync(id);
            if (orderDetail == null)
            {
                return NotFound();
            }
            return Ok(orderDetail);
        }

        [HttpGet("order/{orderId}")]
        public async Task<ActionResult<IEnumerable<OrderDetailDto>>> GetOrderDetailsByOrder(int orderId)
        {
            var orderDetails = await _orderDetailService.GetOrderDetailsByOrderIdAsync(orderId);
            return Ok(orderDetails);
        }

        [HttpGet("product/{productId}")]
        public async Task<ActionResult<IEnumerable<OrderDetailDto>>> GetOrderDetailsByProduct(int productId)
        {
            var orderDetails = await _orderDetailService.GetOrderDetailsByProductIdAsync(productId);
            return Ok(orderDetails);
        }

        [HttpPost("order/{orderId}")]
        public async Task<ActionResult<OrderDetailDto>> AddOrderDetail(int orderId, CreateOrderDetailDto orderDetailDto)
        {
            try
            {
                var createdOrderDetail = await _orderDetailService.AddOrderDetailAsync(orderId, orderDetailDto);
                return CreatedAtAction(
                    nameof(GetOrderDetail),
                    new { id = createdOrderDetail.Id },
                    createdOrderDetail);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al añadir detalle de pedido");
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrderDetail(int id, UpdateOrderDetailDto orderDetailDto)
        {
            try
            {
                await _orderDetailService.UpdateOrderDetailAsync(id, orderDetailDto);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar detalle de pedido");
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrderDetail(int id)
        {
            try
            {
                await _orderDetailService.DeleteOrderDetailAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar detalle de pedido");
                return BadRequest(ex.Message);
            }
        }
    }
}