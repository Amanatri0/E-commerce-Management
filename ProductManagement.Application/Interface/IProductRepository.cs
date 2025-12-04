using ProductManagement.Domain.Entities;
namespace ProductManagement.Application.Interface
{

    public interface IUserRepository
    {
        Task<int> AddUserAsync(User user);
        Task<int> UpdateUserAsync(User user);
        Task<int> DeleteUserAsync(int id);
        Task<User> GetByIdAsync(int id);
        Task<User> GetByEmailAsync(string email);
        Task<List<User>> GetAllUsersAsync();

    }
    

    public  interface IProductRepository
    {
        Task<int> AddAsync(Product product);
        Task<int> UpdateAsync(Product product);
        Task<int> DeleteAsync(int id);
        Task<List<Product>> GetAllAsync();
        Task<Product> GetByNameAsync(string name);
        Task<Product> GetByIdAsync(int id);
    }

    public interface IOrderRepository
    {
        Task<int> CreateOrderAsync(Order order);
        Task<bool> CancelOrderAsync(int id);
        Task<Order?> GetOrderByIdAsync(int id);
        Task<List<Order>> GetAllOrderAsync();
    }
}
