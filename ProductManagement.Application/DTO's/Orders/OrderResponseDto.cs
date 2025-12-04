namespace ProductManagement.Application.DTO_s.Orders
{
    public class OrderResponseDto
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public DateTime orderAt { get; set; }
    
    }
}
