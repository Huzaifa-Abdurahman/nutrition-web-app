
using Microsoft.Data.SqlClient;
using NutritionCalculatorApp.Models;

namespace NutritionCalculatorApp.Services
{
    public class UserProfileService
    {
        private readonly string _connectionString;

        public UserProfileService(IConfiguration configuration)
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
                END;

                IF OBJECT_ID('UserProfiles', 'U') IS NULL
                BEGIN
                    CREATE TABLE UserProfiles
                    (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        UserId INT NOT NULL UNIQUE,
                        Gender NVARCHAR(10) NOT NULL DEFAULT 'Male',
                        Age INT NOT NULL,
                        HeightCm DECIMAL(6,2) NOT NULL,
                        WeightKg DECIMAL(6,2) NOT NULL,
                        ActivityLevel NVARCHAR(50) NOT NULL,
                        FitnessGoal NVARCHAR(50) NOT NULL,
                        CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
                        CONSTRAINT FK_UserProfiles_Users
                        FOREIGN KEY (UserId) REFERENCES Users(Id)
                    );
                END;

                -- Older databases were created before the Gender column existed
                IF COL_LENGTH('UserProfiles', 'Gender') IS NULL
                BEGIN
                    ALTER TABLE UserProfiles
                    ADD Gender NVARCHAR(10) NOT NULL DEFAULT 'Male';
                END;";

            await using SqlConnection con = new(_connectionString);
            await using SqlCommand cmd = new(query, con);
            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<bool> SaveAsync(UserProfile profile)
        {
            await CreateTableAsync();

            string query = @"
                IF EXISTS (SELECT 1 FROM UserProfiles WHERE UserId = @UserId)
                BEGIN
                    UPDATE UserProfiles
                    SET Gender = @Gender,
                        Age = @Age,
                        HeightCm = @HeightCm,
                        WeightKg = @WeightKg,
                        ActivityLevel = @ActivityLevel,
                        FitnessGoal = @FitnessGoal
                    WHERE UserId = @UserId;
                END
                ELSE
                BEGIN
                    INSERT INTO UserProfiles
                    (UserId, Gender, Age, HeightCm, WeightKg, ActivityLevel, FitnessGoal)
                    VALUES
                    (@UserId, @Gender, @Age, @HeightCm, @WeightKg, @ActivityLevel, @FitnessGoal);
                END";

            await using SqlConnection con = new(_connectionString);
            await using SqlCommand cmd = new(query, con);

            cmd.Parameters.AddWithValue("@UserId", profile.UserId);
            cmd.Parameters.AddWithValue("@Gender", profile.Gender);
            cmd.Parameters.AddWithValue("@Age", profile.Age);
            cmd.Parameters.AddWithValue("@HeightCm", profile.HeightCm);
            cmd.Parameters.AddWithValue("@WeightKg", profile.WeightKg);
            cmd.Parameters.AddWithValue("@ActivityLevel", profile.ActivityLevel);
            cmd.Parameters.AddWithValue("@FitnessGoal", profile.FitnessGoal);

            await con.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<UserProfile?> GetByUserIdAsync(int userId)
        {
            await CreateTableAsync();

            string query = "SELECT * FROM UserProfiles WHERE UserId = @UserId";

            await using SqlConnection con = new(_connectionString);
            await using SqlCommand cmd = new(query, con);
            cmd.Parameters.AddWithValue("@UserId", userId);

            await con.OpenAsync();
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return new UserProfile
            {
                Id = Convert.ToInt32(reader["Id"]),
                UserId = Convert.ToInt32(reader["UserId"]),
                Gender = reader["Gender"].ToString()!,
                Age = Convert.ToInt32(reader["Age"]),
                HeightCm = Convert.ToDecimal(reader["HeightCm"]),
                WeightKg = Convert.ToDecimal(reader["WeightKg"]),
                ActivityLevel = reader["ActivityLevel"].ToString()!,
                FitnessGoal = reader["FitnessGoal"].ToString()!,
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
            };
        }

        public async Task<bool> DeleteAsync(int userId)
        {
            await CreateTableAsync();

            string query = "DELETE FROM UserProfiles WHERE UserId = @UserId";

            await using SqlConnection con = new(_connectionString);
            await using SqlCommand cmd = new(query, con);
            cmd.Parameters.AddWithValue("@UserId", userId);

            await con.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }
}
