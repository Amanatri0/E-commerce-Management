using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Application.DTO_s.Products
{
    public class UpdateProductDto
    {
        [Required]
        public string Productname { get; set; }
        public string? Productdesc { get; set; }
        public int? Price { get; set; }

        [Required]
        public int Stock {  get; set; }
    }
}
