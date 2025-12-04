using MySql.Data.MySqlClient;
using ProductManagement.Application.Interface;
using ProductManagement.Domain.Entities;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ProductManagement.Infrastructure.Repositories
{


    public class ProductRepository : IProductRepository
    {

        // connection with the DB.
        private readonly MySqlConnection _connection;

        public ProductRepository(MySqlConnection connection)
        {
            _connection = connection;
        }

        // Add a helper class at the bottom to stop code repeating for checking the _connection.State


        // ADD PRODUCT
        public async Task<int> AddAsync(Product product)
        {

            if (product == null)
            {
                throw new ArgumentNullException(nameof(product), "Please add products");
            }


            try
            {
                if (_connection.State != ConnectionState.Open)
                {
                    await _connection.OpenAsync();
                }


                string query = @"INSERT INTO product (Productname, Productdesc, Price, Stock)
                                VALUES (@productname, @productdescription, @price, @stock)";

                using (var cmd = new MySqlCommand(query, _connection))
                {
                    cmd.Parameters.AddWithValue("@productname", product.Productname);
                    cmd.Parameters.AddWithValue("@productdescription", product.Productdesc);
                    cmd.Parameters.AddWithValue("@price", product.Price);
                    cmd.Parameters.AddWithValue("@stock", product.Stock);


                    await cmd.ExecuteNonQueryAsync();

                    return (int)cmd.LastInsertedId;

                }


            }
            finally
            {
                await _connection.CloseAsync();
            }

        }

        // UPDATE PRODUCT
        public async Task<int> UpdateAsync(Product product)
        {
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product), "Please add products");
            }

            try
            {

                if (_connection.State != ConnectionState.Open)
                {
                    await _connection.OpenAsync();
                }

                string query = @"UPDATE product
                                SET
                                   Productname = @productname,
                                   Productdesc = @productdesc,
                                   Stock = @stock,
                                   Price = @price
                                 WHERE Productid = @id";

                using (var cmd = new MySqlCommand(query, _connection))
                {
                   cmd.Parameters.AddWithValue("@id", product.Productid);
                   cmd.Parameters.AddWithValue("@productname", product.Productname);
                   cmd.Parameters.AddWithValue("@productdesc", product.Productdesc);
                    cmd.Parameters.AddWithValue("@price", product.Price);
                    cmd.Parameters.AddWithValue("@stock", product.Stock);


                    int affectedRows = await cmd.ExecuteNonQueryAsync();

                    return affectedRows;

                }


            }
            finally
            {
                await _connection.CloseAsync();
            }
        }

        // DELETE PRODUCT
        public async Task<int> DeleteAsync(int id)
        {
            if(id <= 0)
            {
                throw new ArgumentException("You have provided wrong id, please enter correct id", nameof(id));
            }

            try
            {

                if (_connection.State != ConnectionState.Open)
                {
                    await _connection.OpenAsync();
                }

                string query = @"DELETE FROM product WHERE Productid = @id";

                using (var cmd = new MySqlCommand(query, _connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    int affectedRows = await cmd.ExecuteNonQueryAsync();

                    return affectedRows;
                }

            }
            finally
            {
                await _connection.CloseAsync();
            }

        }

        // FETCH all the PRODUCTS in the database
        public async Task<List<Product>> GetAllAsync()
        {
            List<Product> products = new List<Product>();

            try
            {

                if (_connection.State != ConnectionState.Open)
                {
                    await _connection.OpenAsync();
                }

                string query = @"SELECT Productid, Productname, Productdesc, Price, Stock, createdAt FROM product";

                using var cmd = new MySqlCommand(query, _connection);

                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync()) {


                    products.Add( new Product(
                        reader.GetInt32("Productid"),
                        reader.GetString("Productname"),
                        reader.GetString("Productdesc"),
                        reader.GetInt32("Price"),
                        reader.GetInt32("Stock"),
                        reader.GetDateTime("createdAt")
                    ));
                }
                

            }
            finally
            {
                await _connection.CloseAsync();
            }

            return products;

        }

        // FETCH single products using name
        public async Task<Product> GetByNameAsync(string name)
        {
            Product? product = null;

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Product name cannot be empty", nameof(name));
            }

            try
            {

                if (_connection.State != ConnectionState.Open)
                {
                    await _connection.OpenAsync();
                }

                string query = @"SELECT Productid, Productname, Productdesc, Price, Stock, createdAt FROM product WHERE Productname = @name";

                using var cmd = new MySqlCommand( query, _connection);

                cmd.Parameters.AddWithValue("@name", name);

                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    product = new Product(
                        reader.GetInt32("Productid"),
                        reader.GetString("Productname"),
                        reader.GetString("Productdesc"),
                        reader.GetInt32("Price"),
                        reader.GetInt32("Stock"),
                        reader.GetDateTime("createdAt")
                        );
                }
            }
            finally
            {
                await _connection.CloseAsync();
            }
            return product;
        }

        // FETCH single products using Id
        public async Task<Product> GetByIdAsync(int id)
        {
            Product? product = null;

            if (id <= 0)
            {
                throw new ArgumentException("Product ID must be greater than zero", nameof(id));

            }

            try
            {

                if (_connection.State != ConnectionState.Open)
                {
                    await _connection.OpenAsync();
                }

                string query = @"SELECT Productid, Productname, Productdesc, Price, Stock, createdAt FROM product WHERE Productid = @id";

                using var cmd = new MySqlCommand(query, _connection);

                cmd.Parameters.AddWithValue("@id", id);

                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    product = new Product(
                        reader.GetInt32("Productid"),
                        reader.GetString("Productname"),
                        reader.GetString("Productdesc"),
                        reader.GetInt32("Price"),
                        reader.GetInt32("Stock"),
                        reader.GetDateTime("createdAt")
                        );
                }
            }
            finally
            {
                await _connection.CloseAsync();
            }
            return product;
        }


    }

}
