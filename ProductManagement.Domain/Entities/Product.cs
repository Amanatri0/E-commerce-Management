namespace ProductManagement.Domain.Entities
{

    public class User
    {
        public int Id { get; private set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateTime createdAt { get; private set; } = DateTime.Now;

        // relation with Orders class, which will check if user has purchased any order
        public List<Order> Orders { get; set; } = new List<Order>();


        public User(int id, string username, string email, string password, DateTime createdAt)
        {
            Id = id;
            Username = username;
            Email = email;
            Password = password;
            this.createdAt = createdAt;
        }
        public User( string username, string email, string password)
        {
            Username = username;
            Email = email;
            Password = password;
        }

    }
    public  class Product
    {
        public int Productid { get; private set; }
        public string Productname { get; set; }
        public string Productdesc { get; set; } = string.Empty;
        public int Price { get; set; }
        public int Stock { get; set; }
        public DateTime createdAt { get; private set; } = DateTime.Now;

        // realtion with the order, which will check if this product has any orders
        public List<Order> Orders { get; set; } = new List<Order>();


        public Product(int productId, string productName, string productDesc, int price, int stock, DateTime createdAt)
        {
            Productid = productId;
            Productname = productName;
            Productdesc = productDesc;
            Price = price;
            Stock = stock;
            this.createdAt = createdAt;

        }

        public Product( string productName, string productDesc, int price, int stock)
        {
            Productname = productName;
            Productdesc = productDesc;
            Price = price;
            Stock = stock;

        }

    }

    public class Order
    {
        public int Id { get; private set; }
        public int Quantity { get; set; }
        
        // user relation
        public int UserId { get; set; }
        public User user { get; set; }

        // product relation 
        public int ProductId { get; set; }
        public Product product { get; set; }


        public DateTime orderAt { get; private set; } = DateTime.Now;


        public Order(int id, int userId, int productId, int quantity, DateTime orderAt)
        {
            Id = id;
            UserId = userId;
            ProductId = productId;
            Quantity = quantity;
            this.orderAt = orderAt;
        }

        public Order( int userId, int productId, int quantity)
        {
            UserId = userId;
            ProductId = productId;
            Quantity = quantity;
        }

    }
}
