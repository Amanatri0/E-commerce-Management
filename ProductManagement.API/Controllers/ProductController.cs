using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductManagement.Application.DTO_s.Products;
using ProductManagement.Application.Interface;
using ProductManagement.Application.Services;

namespace ProductManagement.API.Controllers
{
    [ApiController]
    [Route("api/product")]
    [Authorize]
    public class ProductController : Controller
    {

        private readonly ProductService _productService;
        private readonly IProductRepository _productRepository;

        public ProductController(IProductRepository productRepository, ProductService productService)
        {
            _productRepository = productRepository;
            _productService = productService;
        }

        [AllowAnonymous]
        [HttpGet("all")]
        public async Task<IActionResult> GetAllProduct()
        {

            try
            {
                var allProducts = await _productService.GetAllProductsAsync();

                if (allProducts == null || !allProducts.Any())
                {
                    return NotFound("No products found.");
                };

                return Ok(new
                {
                    message = "Products are available",
                    data = allProducts
                });

            }
            catch (Exception ex) 
                {
                    return BadRequest(ex.Message);
                };

            
        }


            // CREATE PRODUCT
        [HttpPost("create")]
            public async Task<IActionResult> Create(CreateProductDto dto)
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                try
                {
                    var productName = await _productService.CreateProduct(dto);

                    var product = await _productRepository.GetByNameAsync(productName);

                    if (product == null)
                        return NotFound("Product not found after creation");

                    var data = new ProductResponseDto
                    {
                        Productid = product.Productid,
                        Productname = product.Productname,
                        Productdesc = product.Productdesc,
                        Price = product.Price,
                        Stock = product.Stock,
                    };

                    return Ok(new
                    {
                        message = "Product Created Successfully",
                        data = data
                    });
                }
                catch (Exception ex)
                {
                    return BadRequest(ex.Message);
                }
            }

        
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, UpdateProductDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {

                var updated = await _productService.UpdateProduct(id, dto);


                if (!updated)
                {
                    return NotFound("Product not found.");
                }

                var data = new UpdateProductDto
                {
                    Productname = dto.Productname,
                    Productdesc = dto.Productdesc,
                    Price = dto.Price,
                    Stock = dto.Stock,
                };

                return Ok(new
                {
                    message = "Product Created Successfully",
                    data = data
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE product using id 

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {

                var deleted = await _productService.DeleteProduct(id);


                Console.WriteLine($"Deleted product : {deleted}");
                if (!deleted)
                {
                    return NotFound("Product not found.");
                }

                return Ok(new
                {
                    message = $"Product {id} deleted Successfully ",
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
