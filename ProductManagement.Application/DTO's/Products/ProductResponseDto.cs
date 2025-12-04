namespace ProductManagement.Application.DTO_s.Products
{
    public class ProductResponseDto
    {
         public int Productid { get; set; }
         public string Productname { get; set; }
         public string Productdesc { get; set; }
         public int Price { get; set; }
         public int Stock { get; set; }
         public DateTime createdAt { get; set; }
        
    }
}
