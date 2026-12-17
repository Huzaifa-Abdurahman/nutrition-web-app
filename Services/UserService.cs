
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
                SET ANSI_NULLS ON;
                SET QUOTED_IDENTIFIER ON;
                SET ANSI_PADDING ON;
                SET ANSI_WARNINGS ON;
                SET CONCAT_NULL_YIELDS_NULL ON;
                SET ARITHABORT ON;
                SET NUMERIC_ROUNDABORT OFF;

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
                END;

                IF COL_LENGTH('Users', 'AuthProvider') IS NULL
                    ALTER TABLE Users ADD AuthProvider NVARCHAR(30) NULL;

                IF COL_LENGTH('Users', 'ExternalProviderId') IS NULL
                    ALTER TABLE Users ADD ExternalProviderId NVARCHAR(200) NULL;

                IF NOT EXISTS
                (
                    SELECT 1 FROM sys.indexes
                    WHERE name = 'UX_Users_ExternalLogin'
                      AND object_id = OBJECT_ID('Users')
                )
                BEGIN
                    EXEC('
                        CREATE UNIQUE INDEX UX_Users_ExternalLogin
                        ON Users (AuthProvider, ExternalProviderId)
                        WHERE AuthProvider IS NOT NULL
                          AND ExternalProviderId IS NOT NULL
                    ');
                END;";

            await using SqlConnection con = new(_connectionString);
            await using SqlCommand cmd = new(query, con);
            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<User> FindOrCreateGoogleUserAsync(
            string googleId,
            string email,
            string fullName,
            string requestedRole)
        {
            await CreateTableAsync();

            googleId = googleId.Trim();
            email = email.Trim();
            fullName = fullName.Trim();
            requestedRole = string.Equals(
                requestedRole?.Trim(),
                "Nutrition",
                StringComparison.OrdinalIgnoreCase)
                    ? "Nutrition"
                    : "User";

            if (googleId.Length == 0 || email.Length == 0)
                throw new InvalidOperationException("Google did not provide a valid account identifier.");

            if (fullName.Length == 0)
                fullName = email.Split('@')[0];

            await using SqlConnection con = new(_connectionString);
            await con.OpenAsync();

            string findQuery = @"
                SELECT TOP 1 * FROM Users
                WHERE (AuthProvider = 'Google' AND ExternalProviderId = @GoogleId)
                   OR LOWER(Email) = LOWER(@Email)
                ORDER BY CASE
                    WHEN AuthProvider = 'Google' AND ExternalProviderId = @GoogleId
                    THEN 0 ELSE 1 END";

            await using (SqlCommand findCmd = new(findQuery, con))
            {
                findCmd.Parameters.AddWithValue("@GoogleId", googleId);
                findCmd.Parameters.AddWithValue("@Email", email);

                await using SqlDataReader reader = await findCmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    User existing = ReadUser(reader);
                    await reader.CloseAsync();

                    string linkQuery = @"
                        UPDATE Users
                        SET AuthProvider = 'Google',
                            ExternalProviderId = @GoogleId
                        WHERE Id = @Id";

                    await using SqlCommand linkCmd = new(linkQuery, con);
                    linkCmd.Parameters.AddWithValue("@GoogleId", googleId);
                    linkCmd.Parameters.AddWithValue("@Id", existing.Id);
                    await linkCmd.ExecuteNonQueryAsync();

                    return existing;
                }
            }

            User user = new()
            {
                FullName = fullName,
                Email = email,
                Role = requestedRole
            };

            // Google-only accounts receive an unknown random password hash so
            // they cannot be accessed through the password login form.
            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                Guid.NewGuid().ToString("N"));

            string insertQuery = @"
                INSERT INTO Users
                    (FullName, Email, PasswordHash, Role,
                     AuthProvider, ExternalProviderId)
                OUTPUT INSERTED.Id, INSERTED.CreatedAt
                VALUES
                    (@FullName, @Email, @PasswordHash, @Role,
                     'Google', @GoogleId)";

            await using SqlCommand insertCmd = new(insertQuery, con);
            insertCmd.Parameters.AddWithValue("@FullName", user.FullName);
            insertCmd.Parameters.AddWithValue("@Email", user.Email);
            insertCmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
            insertCmd.Parameters.AddWithValue("@Role", user.Role);
            insertCmd.Parameters.AddWithValue("@GoogleId", googleId);

            await using SqlDataReader inserted = await insertCmd.ExecuteReaderAsync();
            await inserted.ReadAsync();
            user.Id = Convert.ToInt32(inserted["Id"]);
            user.CreatedAt = Convert.ToDateTime(inserted["CreatedAt"]);

            return user;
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

            User user = ReadUser(reader);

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
                users.Add(ReadUser(reader));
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

            return ReadUser(reader);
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

        private static User ReadUser(SqlDataReader reader)
        {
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

    }
}
