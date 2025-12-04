using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Application.DTO_s.Orders
{
    public class CreateOrderDto
    {

        [Required]
        [Range(1, int.MaxValue)]
        public int UserId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Required]
        [Range(1, 100, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }
     
    }
}
