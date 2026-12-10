
using Microsoft.Data.SqlClient;
using NutritionCalculatorApp.Models;

namespace NutritionCalculatorApp.Services
{
    public class FoodService
    {
        private readonly string _connectionString;

        public FoodService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string not found.");
        }

        public async Task CreateTableAsync()
        {
            string query = @"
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
                END;";

            await using SqlConnection con = new(_connectionString);
            await using SqlCommand cmd = new(query, con);
            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<bool> AddAsync(FoodItem food)
        {
            await CreateTableAsync();

            string query = @"
                INSERT INTO FoodItems
                (FoodName, Category, Calories, Protein, Carbs, Fats,
                 Fiber, Sugar, ImageUrl)
                VALUES
                (@FoodName, @Category, @Calories, @Protein, @Carbs,
                 @Fats, @Fiber, @Sugar, @ImageUrl)";

            await using SqlConnection con = new(_connectionString);
            await using SqlCommand cmd = new(query, con);

            AddParameters(cmd, food);

            await con.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> UpdateAsync(FoodItem food)
        {
            await CreateTableAsync();

            string query = @"
                UPDATE FoodItems SET
                    FoodName = @FoodName,
                    Category = @Category,
                    Calories = @Calories,
                    Protein = @Protein,
                    Carbs = @Carbs,
                    Fats = @Fats,
                    Fiber = @Fiber,
                    Sugar = @Sugar,
                    ImageUrl = @ImageUrl
                WHERE Id = @Id";

            await using SqlConnection con = new(_connectionString);
            await using SqlCommand cmd = new(query, con);

            AddParameters(cmd, food);
            cmd.Parameters.AddWithValue("@Id", food.Id);

            await con.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            await CreateTableAsync();

            string query = "DELETE FROM FoodItems WHERE Id = @Id";

            await using SqlConnection con = new(_connectionString);
            await using SqlCommand cmd = new(query, con);
            cmd.Parameters.AddWithValue("@Id", id);

            await con.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<List<FoodItem>> GetAllAsync()
        {
            await CreateTableAsync();

            List<FoodItem> foods = new();

            string query = "SELECT * FROM FoodItems ORDER BY FoodName";

            await using SqlConnection con = new(_connectionString);
            await using SqlCommand cmd = new(query, con);

            await con.OpenAsync();
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
                foods.Add(MapFood(reader));

            return foods;
        }

        public async Task<FoodItem?> GetByIdAsync(int id)
        {
            await CreateTableAsync();

            string query = "SELECT * FROM FoodItems WHERE Id = @Id";

            await using SqlConnection con = new(_connectionString);
            await using SqlCommand cmd = new(query, con);
            cmd.Parameters.AddWithValue("@Id", id);

            await con.OpenAsync();
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            return await reader.ReadAsync() ? MapFood(reader) : null;
        }

        public async Task<List<FoodItem>> SearchAsync(string searchText)
        {
            await CreateTableAsync();

            List<FoodItem> foods = new();

            string query = @"
                SELECT * FROM FoodItems
                WHERE FoodName LIKE @Search
                   OR Category LIKE @Search
                ORDER BY FoodName";

            await using SqlConnection con = new(_connectionString);
            await using SqlCommand cmd = new(query, con);
            cmd.Parameters.AddWithValue("@Search", $"%{searchText}%");

            await con.OpenAsync();
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
                foods.Add(MapFood(reader));

            return foods;
        }

        private static void AddParameters(SqlCommand cmd, FoodItem food)
        {
            cmd.Parameters.AddWithValue("@FoodName", food.FoodName);
            cmd.Parameters.AddWithValue("@Category", food.Category);
            cmd.Parameters.AddWithValue("@Calories", food.Calories);
            cmd.Parameters.AddWithValue("@Protein", food.Protein);
            cmd.Parameters.AddWithValue("@Carbs", food.Carbs);
            cmd.Parameters.AddWithValue("@Fats", food.Fats);
            cmd.Parameters.AddWithValue("@Fiber", food.Fiber);
            cmd.Parameters.AddWithValue("@Sugar", food.Sugar);
            cmd.Parameters.AddWithValue("@ImageUrl",
                (object?)food.ImageUrl ?? DBNull.Value);
        }

        private static FoodItem MapFood(SqlDataReader reader)
        {
            return new FoodItem
            {
                Id = Convert.ToInt32(reader["Id"]),
                FoodName = reader["FoodName"].ToString()!,
                Category = reader["Category"].ToString()!,
                Calories = Convert.ToDecimal(reader["Calories"]),
                Protein = Convert.ToDecimal(reader["Protein"]),
                Carbs = Convert.ToDecimal(reader["Carbs"]),
                Fats = Convert.ToDecimal(reader["Fats"]),
                Fiber = Convert.ToDecimal(reader["Fiber"]),
                Sugar = Convert.ToDecimal(reader["Sugar"]),
                ImageUrl = reader["ImageUrl"] == DBNull.Value
                    ? "images/foods/default.jpg"
                    : reader["ImageUrl"].ToString()!,
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
            };
        }
    }
}
