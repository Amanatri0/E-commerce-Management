using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Application.DTO_s.Products
{
    public class CreateProductDto
    {

        // Rather than adding the Productid add a Guid. every product will have a unique Guid to fetch the single product

        [Required(ErrorMessage = "Product name cannot be empty")]
        public string Productname {  get; set; }

        [Required(ErrorMessage ="Please provide some details of the product")]
        public string Productdesc { get; set; }

        [Required]
        public int Price { get; set; }

        [Required]
        [Range(1, 100, ErrorMessage ="Stock must be greater than 0")]
        public int Stock {  get; set; }
    }
}
