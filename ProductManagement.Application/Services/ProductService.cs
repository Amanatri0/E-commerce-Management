using ProductManagement.Application.DTO_s.Products;
using ProductManagement.Application.Interface;
using ProductManagement.Domain.Entities;

namespace ProductManagement.Application.Services
{
    public class ProductService
    {

        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        // GET all the products
      
        public async Task<List<ProductResponseDto>> GetAllProductsAsync()
        {
            var products = await _productRepository.GetAllAsync();

            if (products == null || !products.Any())
            {
                return new List<ProductResponseDto>();
            }

            var response = products.Select(items => new ProductResponseDto
            {
                Productid = items.Productid,
                Productname = items.Productname,
                Productdesc = items.Productdesc,
                Price = items.Price,
                Stock = items.Stock,
                createdAt = items.createdAt

            }).ToList();

            return response;
           
        }


        // CREATE prduct
        public async Task<string> CreateProduct(CreateProductDto dto)
        {

            var existingProduct = await _productRepository.GetByNameAsync(dto.Productname);  // Rather than adding the Productid add a Guid. every product will have a unique Guid to fetch the single product

            //CHEECK for existing product
            if (existingProduct != null)
            {
                throw new Exception("Product already registered.");
            }

            var newProduct = new Product(dto.Productname, dto.Productdesc, dto.Price, dto.Stock);

            if (newProduct.Price <= 0)
            {
                throw new ArgumentException("Price cannot be less than of equal to 0");
            }

            await _productRepository.AddAsync(newProduct);

            return newProduct.Productname ;

        }


        // UPDATE service endpoint

        public async Task<bool> UpdateProduct(int id, UpdateProductDto dto)
        {
            var existingProduct = await _productRepository.GetByIdAsync(id);

            if (existingProduct == null)
                return false;


            if (existingProduct.Productname == dto.Productname)
            {
                throw new ArgumentException("Name with the same product already exists");
            }

            if (dto.Stock <= 0)
            {
                throw new ArgumentException("Stock must be greater than 0");
            }

            
            if (dto.Price.HasValue && dto.Price.Value <= 0)
            {
                throw new ArgumentException("Price must be greater than 0");
            }

          
            if (!string.IsNullOrWhiteSpace(dto.Productname))
            {
                existingProduct.Productname = dto.Productname;
            }

            
            if (!string.IsNullOrWhiteSpace(dto.Productdesc))
            {
                existingProduct.Productdesc = dto.Productdesc;
            }

            
            if (dto.Price.HasValue)
            {
                existingProduct.Price = dto.Price.Value;
            }

            
            existingProduct.Stock = dto.Stock;

            await _productRepository.UpdateAsync(existingProduct);

            return true;
        }

        // DELETE service endpoint
        public async Task<bool> DeleteProduct(int id)
        {

            var existingProduct = await _productRepository.GetByIdAsync(id);

            if (existingProduct == null)
            {
                return false;
            }

            await _productRepository.DeleteAsync(existingProduct.Productid);

            return true;
        }
    }
}
