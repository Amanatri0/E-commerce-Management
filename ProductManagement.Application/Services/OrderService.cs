using ProductManagement.Application.DTO_s.Orders;
using ProductManagement.Application.Interface;
using ProductManagement.Domain.Entities;

namespace ProductManagement.Application.Services
{
    public class OrderService
    {

        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        // CREATE order 

        public async Task<int> CreateOrder(CreateOrderDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Order details are required");

            // Create domain entity
            var order = new Order(
                dto.UserId,
                dto.ProductId,
                dto.Quantity
            );

           
            var orderId = await _orderRepository.CreateOrderAsync(order);

            return orderId;
        }

    }
}
