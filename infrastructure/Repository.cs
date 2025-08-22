using Microsoft.Data.Sqlite;
using Models;

namespace Infrastructure
{
    public class Repository
    {
        private readonly string connectionString;

        public Repository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public async Task SaveUser(User user)
        {
            try
            {
                await using var connection = new SqliteConnection(connectionString);

                if (connection.State != System.Data.ConnectionState.Open)
                    await connection.OpenAsync();

                await using var command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO users (Name, Email, Password)
            VALUES ($name, $email, $password);";

                command.Parameters.AddWithValue("$name", user.Name);
                command.Parameters.AddWithValue("$email", user.Email);
                command.Parameters.AddWithValue("$password", user.Password);

                await command.ExecuteNonQueryAsync();
            }
            catch (SqliteException ex)
            {
                // Handle specific SQLite exceptions if needed
                Console.WriteLine($"SQLite error: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                // Handle invalid operation exceptions
                Console.WriteLine($"Invalid operation: {ex.Message}");
            }
            catch (Exception ex)
            {
                // Handle general exceptions
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }

        public async Task<User?> GetUserByEmail(string email)
        {
            try
            {
                await using var connection = new SqliteConnection(connectionString);

                if (connection.State != System.Data.ConnectionState.Open)
                    await connection.OpenAsync();

                await using var command = connection.CreateCommand();
                command.CommandText = "SELECT * FROM users WHERE Email = $email;";
                command.Parameters.AddWithValue("$email", email);

                await using var reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return new User(
                        reader.GetString(reader.GetOrdinal("Name")),
                        reader.GetString(reader.GetOrdinal("Email")),
                        reader.GetString(reader.GetOrdinal("Password"))
                    )
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("Id"))
                    };
                    
                }
            }
            catch (SqliteException ex)
            {
                // Handle specific SQLite exceptions if needed
                Console.WriteLine($"SQLite error: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                // Handle invalid operation exceptions
                Console.WriteLine($"Invalid operation: {ex.Message}");
            }
            catch (Exception ex)
            {
                // Handle general exceptions
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            return null;
        }
    }
}