using MySql.Data.MySqlClient;
using ProductManagement.Application.Interface;
using ProductManagement.Domain.Entities;
using System.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mysqlx;

namespace ProductManagement.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {


        private readonly MySqlConnection _connection;

        public OrderRepository(MySqlConnection connection)
        {
            _connection = connection;
        }


        // CREATE  an Order
        public async Task<int> CreateOrderAsync(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order), "Please place an order");

            try
            {
                if (_connection.State != ConnectionState.Open)
                    await _connection.OpenAsync();

                // Start transaction
                using var transaction = _connection.BeginTransaction();

                try
                {
                    // Check stock for the product
                    const string stockQuery = @"SELECT Stock FROM product WHERE Productid = @productId";

                    using (var stockCmd = new MySqlCommand(stockQuery, _connection, transaction))
                    {
                        stockCmd.Parameters.AddWithValue("@productId", order.ProductId);

                        var result = await stockCmd.ExecuteScalarAsync();

                        if (result == null || result == DBNull.Value)
                            throw new ArgumentException("There is no product with that id.", nameof(order.ProductId));

                        int stockAvailable = Convert.ToInt32(result);

                        if (stockAvailable < order.Quantity)
                            throw new ArgumentException(
                                $"Stock available {stockAvailable}, please order accordingly.",
                                nameof(order.Quantity));
                    }

                    // Insert order
                    const string insertOrderQuery = @"INSERT INTO orders (UserId, ProductId, quantity, orderAt)
                                                     VALUES (@userId, @productId, @quantity, @orderAt);";

                    long newOrderId;

                    using (var insertCmd = new MySqlCommand(insertOrderQuery, _connection, transaction))
                    {
                        insertCmd.Parameters.AddWithValue("@userId", order.UserId);
                        insertCmd.Parameters.AddWithValue("@productId", order.ProductId);
                        insertCmd.Parameters.AddWithValue("@quantity", order.Quantity);
                        insertCmd.Parameters.AddWithValue("@orderAt", order.orderAt);

                        await insertCmd.ExecuteNonQueryAsync();
                        newOrderId = insertCmd.LastInsertedId;
                    }

                    // Update product stock
                    const string updateStockQuery = @"UPDATE product
                                                        SET Stock = Stock - @quantity
                                                        WHERE Productid = @productId;";

                    using (var updateCmd = new MySqlCommand(updateStockQuery, _connection, transaction))
                    {
                        updateCmd.Parameters.AddWithValue("@productId", order.ProductId);
                        updateCmd.Parameters.AddWithValue("@quantity", order.Quantity);

                        var affected = await updateCmd.ExecuteNonQueryAsync();

                        if (affected == 0)
                            throw new Exception("Failed to update product stock.");
                    }

                    transaction.Commit();

                    return (int)newOrderId;
                }
                catch
                { 
                    transaction.Rollback();
                    throw;
                }
            }
            finally
            {
                await _connection.CloseAsync();
            }
        }


        // CANCEL the Order placed
        public Task<bool> CancelOrderAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<Order>> GetAllOrderAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<Order> GetOrderByIdAsync(int id)
        {
            Order? order = null;

            if (id <= 0)
            {
                throw new ArgumentException("Product name cannot be empty", nameof(id));
            }

            try
            {

                if (_connection.State != ConnectionState.Open)
                {
                    await _connection.OpenAsync();
                }

                string getOrderQuery = @"SELECT Id, UserId, ProductId, Quantity, orderAt FROM orders WHERE Id = @id";

                using var cmd = new MySqlCommand(getOrderQuery, _connection);
                
                cmd.Parameters.AddWithValue("@id", id);

                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    order = new Order
                    (
                        reader.GetInt32("Id"),
                        reader.GetInt32("UserId"),
                        reader.GetInt32("ProductId"),
                        reader.GetInt32("Quantity"),
                        reader.GetDateTime("orderAt")
                    );
                };

            }
            finally
            {
                await _connection.CloseAsync();
            }

            return order;
        }

    }
}
