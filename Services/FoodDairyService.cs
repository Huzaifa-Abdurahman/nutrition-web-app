
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using NutritionCalculatorApp.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NutritionCalculatorApp.Services
{
    public class FoodDiaryService
    {
        private readonly string _connectionString;

        public FoodDiaryService(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Connection string not found.");
        }

        // CREATE TABLES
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

                IF OBJECT_ID('FoodItems', 'U') IS NULL
                BEGIN
                    CREATE TABLE FoodItems
                    (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        FoodName NVARCHAR(100) NOT NULL,
                        Category NVARCHAR(50) NOT NULL,
                        Calories DECIMAL(10,2) NOT NULL,
                        Protein DECIMAL(10,2) NOT NULL,
                        Carbs DECIMAL(10,2) NOT NULL,
                        Fats DECIMAL(10,2) NOT NULL,
                        Fiber DECIMAL(10,2) NOT NULL,
                        Sugar DECIMAL(10,2) NOT NULL,
                        ImageUrl NVARCHAR(500) NULL,
                        CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
                    );
                END;

                IF OBJECT_ID('FoodDiaryEntries', 'U') IS NULL
                BEGIN
                    CREATE TABLE FoodDiaryEntries
                    (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        UserId INT NOT NULL,
                        FoodId INT NOT NULL,
                        MealType NVARCHAR(30) NOT NULL,
                        QuantityInGrams DECIMAL(10,2) NOT NULL,
                        EntryDate DATE NOT NULL,
                        CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),

                        CONSTRAINT FK_FoodDiary_Users
                            FOREIGN KEY (UserId) REFERENCES Users(Id),

                        CONSTRAINT FK_FoodDiary_Foods
                            FOREIGN KEY (FoodId) REFERENCES FoodItems(Id)
                    );
                END;
            ";

            await using SqlConnection con =
                new SqlConnection(_connectionString);

            await using SqlCommand cmd =
                new SqlCommand(query, con);

            await con.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
        }

        // ADD FOOD DIARY ENTRY
        public async Task<bool> AddAsync(FoodDiaryEntry entry)
        {
            await CreateTableAsync();

            string query = @"
                INSERT INTO FoodDiaryEntries
                (
                    UserId,
                    FoodId,
                    MealType,
                    QuantityInGrams,
                    EntryDate
                )
                VALUES
                (
                    @UserId,
                    @FoodId,
                    @MealType,
                    @Quantity,
                    @EntryDate
                );
            ";

            await using SqlConnection con =
                new SqlConnection(_connectionString);

            await using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@UserId", entry.UserId);
            cmd.Parameters.AddWithValue("@FoodId", entry.FoodId);
            cmd.Parameters.AddWithValue("@MealType", entry.MealType);
            cmd.Parameters.AddWithValue("@Quantity", entry.QuantityInGrams);
            cmd.Parameters.AddWithValue("@EntryDate", entry.EntryDate.Date);

            await con.OpenAsync();

            int rows = await cmd.ExecuteNonQueryAsync();

            return rows > 0;
        }

        // UPDATE FOOD DIARY ENTRY
        public async Task<bool> UpdateAsync(FoodDiaryEntry entry)
        {
            await CreateTableAsync();

            string query = @"
                UPDATE FoodDiaryEntries
                SET
                    FoodId = @FoodId,
                    MealType = @MealType,
                    QuantityInGrams = @Quantity,
                    EntryDate = @EntryDate
                WHERE
                    Id = @Id
                    AND UserId = @UserId;
            ";

            await using SqlConnection con =
                new SqlConnection(_connectionString);

            await using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Id", entry.Id);
            cmd.Parameters.AddWithValue("@UserId", entry.UserId);
            cmd.Parameters.AddWithValue("@FoodId", entry.FoodId);
            cmd.Parameters.AddWithValue("@MealType", entry.MealType);
            cmd.Parameters.AddWithValue("@Quantity", entry.QuantityInGrams);
            cmd.Parameters.AddWithValue("@EntryDate", entry.EntryDate.Date);

            await con.OpenAsync();

            int rows = await cmd.ExecuteNonQueryAsync();

            return rows > 0;
        }

        // DELETE FOOD DIARY ENTRY
        public async Task<bool> DeleteAsync(int id, int userId)
        {
            await CreateTableAsync();

            string query = @"
                DELETE FROM FoodDiaryEntries
                WHERE Id = @Id AND UserId = @UserId;
            ";

            await using SqlConnection con =
                new SqlConnection(_connectionString);

            await using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@UserId", userId);

            await con.OpenAsync();

            int rows = await cmd.ExecuteNonQueryAsync();

            return rows > 0;
        }

        // GET DAILY FOOD ENTRIES
        public async Task<List<FoodDiaryEntry>> GetDailyEntriesAsync(
            int userId,
            DateTime date)
        {
            await CreateTableAsync();

            List<FoodDiaryEntry> entries = new();

            string query = @"
                SELECT
                    d.Id,
                    d.UserId,
                    d.FoodId,
                    d.MealType,
                    d.QuantityInGrams,
                    d.EntryDate,
                    d.CreatedAt,

                    f.FoodName,
                    f.Category,
                    f.Calories,
                    f.Protein,
                    f.Carbs,
                    f.Fats,
                    f.Fiber,
                    f.Sugar,
                    f.ImageUrl

                FROM FoodDiaryEntries d

                INNER JOIN FoodItems f
                    ON d.FoodId = f.Id

                WHERE
                    d.UserId = @UserId
                    AND d.EntryDate = @Date

                ORDER BY d.Id DESC;
            ";

            await using SqlConnection con =
                new SqlConnection(_connectionString);

            await using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@Date", date.Date);

            await con.OpenAsync();

            await using SqlDataReader reader =
                await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                FoodItem food = new FoodItem
                {
                    Id = Convert.ToInt32(reader["FoodId"]),

                    FoodName = reader["FoodName"].ToString()!,

                    Category = reader["Category"].ToString()!,

                    Calories = Convert.ToDecimal(reader["Calories"]),

                    Protein = Convert.ToDecimal(reader["Protein"]),

                    Carbs = Convert.ToDecimal(reader["Carbs"]),

                    Fats = Convert.ToDecimal(reader["Fats"]),

                    Fiber = Convert.ToDecimal(reader["Fiber"]),

                    Sugar = Convert.ToDecimal(reader["Sugar"]),

                    ImageUrl = reader["ImageUrl"] == DBNull.Value
                        ? ""
                        : reader["ImageUrl"].ToString()!
                };

                FoodDiaryEntry entry = new FoodDiaryEntry
                {
                    Id = Convert.ToInt32(reader["Id"]),

                    UserId = Convert.ToInt32(reader["UserId"]),

                    FoodId = Convert.ToInt32(reader["FoodId"]),

                    MealType = reader["MealType"].ToString()!,

                    QuantityInGrams =
                        Convert.ToDecimal(reader["QuantityInGrams"]),

                    EntryDate =
                        Convert.ToDateTime(reader["EntryDate"]),

                    CreatedAt =
                        Convert.ToDateTime(reader["CreatedAt"]),

                    Food = food
                };

                entries.Add(entry);
            }

            return entries;
        }

        // GET DAILY NUTRITION TOTALS
        public async Task<Dictionary<string, decimal>> GetDailyTotalsAsync(
            int userId,
            DateTime date)
        {
            await CreateTableAsync();

            string query = @"
                SELECT

                    COALESCE(
                        SUM(f.Calories * d.QuantityInGrams / 100.0), 0
                    ) AS Calories,

                    COALESCE(
                        SUM(f.Protein * d.QuantityInGrams / 100.0), 0
                    ) AS Protein,

                    COALESCE(
                        SUM(f.Carbs * d.QuantityInGrams / 100.0), 0
                    ) AS Carbs,

                    COALESCE(
                        SUM(f.Fats * d.QuantityInGrams / 100.0), 0
                    ) AS Fats,

                    COALESCE(
                        SUM(f.Fiber * d.QuantityInGrams / 100.0), 0
                    ) AS Fiber,

                    COALESCE(
                        SUM(f.Sugar * d.QuantityInGrams / 100.0), 0
                    ) AS Sugar

                FROM FoodDiaryEntries d

                INNER JOIN FoodItems f
                    ON d.FoodId = f.Id

                WHERE
                    d.UserId = @UserId
                    AND d.EntryDate = @Date;
            ";

            await using SqlConnection con =
                new SqlConnection(_connectionString);

            await using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@Date", date.Date);

            await con.OpenAsync();

            await using SqlDataReader reader =
                await cmd.ExecuteReaderAsync();

            Dictionary<string, decimal> totals = new();

            if (await reader.ReadAsync())
            {
                totals["Calories"] =
                    Convert.ToDecimal(reader["Calories"]);

                totals["Protein"] =
                    Convert.ToDecimal(reader["Protein"]);

                totals["Carbs"] =
                    Convert.ToDecimal(reader["Carbs"]);

                totals["Fats"] =
                    Convert.ToDecimal(reader["Fats"]);

                totals["Fiber"] =
                    Convert.ToDecimal(reader["Fiber"]);

                totals["Sugar"] =
                    Convert.ToDecimal(reader["Sugar"]);
            }

            return totals;
        }
    }
}
