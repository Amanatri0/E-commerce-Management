using MySql.Data.MySqlClient;
using ProductManagement.Application.Interface;
using ProductManagement.Domain.Entities;
using System.Data;
using System.Text;

namespace ProductManagement.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {

        private readonly MySqlConnection _connection;

        public UserRepository(MySqlConnection connection)
        {
            _connection = connection;
        }

        public async Task<int> AddUserAsync(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user),"Please provide user details");
            }

            try
            {

                if (_connection.State != ConnectionState.Open)
                {
                    await _connection.OpenAsync();
                }


                string query = @"INSERT INTO users (Username, Email, Password )
                                VALUES (@name, @email, @password)";

               

                using (var cmd = new MySqlCommand(query, _connection))
                {
                    cmd.Parameters.AddWithValue("@name", user.Username);
                    cmd.Parameters.AddWithValue("@email", user.Email);
                    cmd.Parameters.AddWithValue("@password", user.Password);

                    await cmd.ExecuteNonQueryAsync();

                    return (int)cmd.LastInsertedId;
                } ;
            }
            finally
            {
                await _connection.CloseAsync();
            }
        }

        // UPDATE user

        public async Task<int> UpdateUserAsync(User user)
        {



            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "Please provide user details");
            }

            try
            {

                if (_connection.State != ConnectionState.Open)
                {
                    await _connection.OpenAsync();
                }


                string query = @"UPDATE users
                                  SET
                                    Username = @name,
                                    Email = @email,
                                    Password = @password,
                                  WHERE Id = @id
                                ";

                using (var cmd = new MySqlCommand(query, _connection))
                {
                    cmd.Parameters.AddWithValue("@id", user.Id);
                    cmd.Parameters.AddWithValue("@name", user.Username);
                    cmd.Parameters.AddWithValue("@email", user.Email);
                    cmd.Parameters.AddWithValue("@password", user.Password);
                  

                    int affecteRows = await cmd.ExecuteNonQueryAsync();
                    return affecteRows;
                };

                
            }
            finally
            {
                await _connection.CloseAsync();
            }
        }

        // DELETE user ---> user will actually not be deleted but disabled to use the app, untill relogin or enabled
        public async Task<int> DeleteUserAsync(int id)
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


                string query = @"DELETE FROM users WHERE Id = @id";

                using (var cmd = new MySqlCommand(query, _connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);


                    int affecteRows = await cmd.ExecuteNonQueryAsync();
                    return affecteRows;
                };


            }
            finally
            {
                await _connection.CloseAsync();
            }
        }

        // FETCH all the users in the database
        public async Task<List<User>> GetAllUsersAsync()
        {
            List<User> users = new List<User>();

            try
            {

                if (_connection.State != ConnectionState.Open)
                {
                    await _connection.OpenAsync();
                }


                string query = @"SELECT Id, Username, Password, Email, createdAt FROM users";

                using var cmd = new MySqlCommand(query, _connection);

                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync()) {

                    users.Add(new User(
                        reader.GetInt32("Id"),
                        reader.GetString("Username"),
                        reader.GetString("Email"),
                        reader.GetString("Password"),
                        reader.GetDateTime("createdAt")
                        )
                    );
                }

            }
            finally
            {
                await _connection.CloseAsync();
            }

            return users;
        }

        // FETCH user by Email
        public async Task<User> GetByEmailAsync(string email)
        {

            User? users = null;

            Console.WriteLine($"Email address : {email}");

            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentNullException(nameof(email), "Email cannot be empty");
            }

            try
            {

                if (_connection.State != ConnectionState.Open)
                {
                    await _connection.OpenAsync();
                }


                string query = @"SELECT Id, Username, Email, Password, createdAt FROM users WHERE Email = @email";

                using var cmd = new MySqlCommand(query, _connection);

                cmd.Parameters.AddWithValue("@email", email);

                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {

                    users = new User(
                        reader.GetInt32("Id"),
                        reader.GetString("Username"),
                        reader.GetString("Email"),
                        reader.GetString("Password"),
                        reader.GetDateTime("createdAt")
                     );
                }

            }
            finally
            {
                await _connection.CloseAsync();
            }

            //Console.WriteLine( $"Users : {users.Email} {users.Id}");

            return users;
           
        }

        // FETCH user by ID
        public async Task<User> GetByIdAsync(int id)
        {
            User? users = null;

            if (id <= 0)
            {
                throw new ArgumentException("You have provided wrong id, please enter correct id", nameof(id));
            }

            try
            {

                if (_connection.State != ConnectionState.Open)
                {
                    await _connection.OpenAsync();
                }


                string query = @"SELECT Id, Username, Password, Email, createdAt FROM users WHERE Id = @id";

                using var cmd = new MySqlCommand(query, _connection);

                cmd.Parameters.AddWithValue("@id", id);

                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {

                    users = new User(
                        reader.GetInt32("Id"),
                        reader.GetString("Username"),
                        reader.GetString("Email"),
                        reader.GetString("Password"),
                        reader.GetDateTime("createdAt")
                     );
                }

            }
            finally
            {
                await _connection.CloseAsync();
            }

            return users;
        }

        
    }
}
