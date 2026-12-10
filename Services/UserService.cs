
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Identity;
using NutritionCalculatorApp.Models;

namespace NutritionCalculatorApp.Services
{
    public class UserService
    {
        private readonly string _connectionString;
        private readonly PasswordHasher<User> _passwordHasher = new();

        public UserService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string not found.");
        }

        public async Task CreateTableAsync()
        {
            string query = @"
                IF OBJECT_ID('Users', 'U') IS NULL
                BEGIN
                    CREATE TABLE Users
                    (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        FullName NVARCHAR(100) NOT NULL,
                        Email NVARCHAR(150) NOT NULL UNIQUE,
                        PasswordHash NVARCHAR(500) NOT NULL,
                        Role NVARCHAR(30) NOT NULL DEFAULT 'User',
                        CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
                    );
                END";

            await using SqlConnection con = new(_connectionString);
            await using SqlCommand cmd = new(query, con);
            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<bool> RegisterAsync(User user, string password)
        {
            await CreateTableAsync();

            user.PasswordHash = _passwordHasher.HashPassword(user, password);

            string query = @"
                INSERT INTO Users (FullName, Email, PasswordHash, Role)
                VALUES (@FullName, @Email, @PasswordHash, @Role)";

            await using SqlConnection con = new(_connectionString);
            await using SqlCommand cmd = new(query, con);

            cmd.Parameters.AddWithValue("@FullName", user.FullName);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
            cmd.Parameters.AddWithValue("@Role", user.Role);

            await con.OpenAsync();

            try
            {
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                return false; // Email already exists
            }
        }

        public async Task<User?> LoginAsync(string email, string password)
        {
            await CreateTableAsync();

            string query = "SELECT * FROM Users WHERE Email = @Email";

            await using SqlConnection con = new(_connectionString);
            await using SqlCommand cmd = new(query, con);
            cmd.Parameters.AddWithValue("@Email", email);

            await con.OpenAsync();

            await using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            User user = new()
            {
                Id = Convert.ToInt32(reader["Id"]),
                FullName = reader["FullName"].ToString()!,
                Email = reader["Email"].ToString()!,
                PasswordHash = reader["PasswordHash"].ToString()!,
                Role = reader["Role"].ToString()!,
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
            };

            var result = _passwordHasher.VerifyHashedPassword(
                user, user.PasswordHash, password);

            return result == PasswordVerificationResult.Failed ? null : user;
        }

        public async Task<List<User>> GetAllAsync()
        {
            await CreateTableAsync();

            List<User> users = new();

            string query = "SELECT * FROM Users ORDER BY Id DESC";

            await using SqlConnection con = new(_connectionString);
            await using SqlCommand cmd = new(query, con);

            await con.OpenAsync();

            await using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                users.Add(new User
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    FullName = reader["FullName"].ToString()!,
                    Email = reader["Email"].ToString()!,
                    PasswordHash = reader["PasswordHash"].ToString()!,
                    Role = reader["Role"].ToString()!,
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                });
            }

            return users;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            await CreateTableAsync();

            string query = "SELECT * FROM Users WHERE Id = @Id";

            await using SqlConnection con = new(_connectionString);
            await using SqlCommand cmd = new(query, con);
            cmd.Parameters.AddWithValue("@Id", id);

            await con.OpenAsync();

            await using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return new User
            {
                Id = Convert.ToInt32(reader["Id"]),
                FullName = reader["FullName"].ToString()!,
                Email = reader["Email"].ToString()!,
                PasswordHash = reader["PasswordHash"].ToString()!,
                Role = reader["Role"].ToString()!,
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            await CreateTableAsync();

            string query = "DELETE FROM Users WHERE Id = @Id";

            await using SqlConnection con = new(_connectionString);
            await using SqlCommand cmd = new(query, con);
            cmd.Parameters.AddWithValue("@Id", id);

            await con.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> UpdateAsync(User user)
        {
            await CreateTableAsync();

            string query = @"
        UPDATE Users
        SET FullName = @FullName,
            Email = @Email,
            Role = @Role
        WHERE Id = @Id";

            await using SqlConnection con = new(_connectionString);
            await using SqlCommand cmd = new(query, con);

            cmd.Parameters.AddWithValue("@Id", user.Id);
            cmd.Parameters.AddWithValue("@FullName", user.FullName);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@Role", user.Role);

            await con.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

    }
}
