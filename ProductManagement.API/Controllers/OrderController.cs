using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductManagement.Application.DTO_s.Orders;
using ProductManagement.Application.Interface;
using ProductManagement.Application.Services;

namespace ProductManagement.API.Controllers
{
    [Authorize]
    [Route("api/order")]
    [ApiController]
    public class OrderController : Controller
    {
       
        private readonly IOrderRepository _orderRepository;
        private readonly OrderService _orderService;


        public OrderController(IOrderRepository orderRepository, OrderService orderService)
        {
            _orderRepository = orderRepository;
            _orderService = orderService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(CreateOrderDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            };


            try
            {
                var orderCreate = await _orderService.CreateOrder(dto);

                var orderDetails = await _orderRepository.GetOrderByIdAsync(orderCreate);

                if (orderDetails == null)
                {
                    return NotFound("Order not found after creation");
                }

                var data = new OrderResponseDto
                {
                    OrderId = orderDetails.Id,
                    UserId = orderDetails.UserId,
                    ProductId = orderDetails.ProductId,
                    Quantity = orderDetails.Quantity,
                    orderAt = orderDetails.orderAt
                };

                return Ok(new
                {
                    message = "Order created successfully",
                    data = data
                });

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
                
            }
        }

    }
}
