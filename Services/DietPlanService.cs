
using Microsoft.Data.SqlClient;
using NutritionCalculatorApp.Models;

namespace NutritionCalculatorApp.Services
{
    public class DietPlanService
    {
        private readonly string _connectionString;

        public DietPlanService(IConfiguration configuration)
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

                IF OBJECT_ID('DietPlans', 'U') IS NULL
                BEGIN
                    CREATE TABLE DietPlans
                    (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        PlanName NVARCHAR(100) NOT NULL,
                        Description NVARCHAR(MAX) NOT NULL,
                        FitnessGoal NVARCHAR(50) NOT NULL,
                        EstimatedCalories DECIMAL(10,2) NOT NULL DEFAULT 0,
                        ImageUrl NVARCHAR(500) NULL,
                        IsCustom BIT NOT NULL DEFAULT 0,
                        CreatedByUserId INT NULL,
                        CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
                        CONSTRAINT FK_DietPlans_Users
                            FOREIGN KEY (CreatedByUserId) REFERENCES Users(Id)
                    );
                END;

                IF OBJECT_ID('DietPlanMeals', 'U') IS NULL
                BEGIN
                    CREATE TABLE DietPlanMeals
                    (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        DietPlanId INT NOT NULL,
                        FoodId INT NOT NULL,
                        MealType NVARCHAR(30) NOT NULL,
                        QuantityInGrams DECIMAL(10,2) NOT NULL,
                        CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
                        CONSTRAINT FK_DietPlanMeals_Plans
                            FOREIGN KEY (DietPlanId) REFERENCES DietPlans(Id),
                        CONSTRAINT FK_DietPlanMeals_Foods
                            FOREIGN KEY (FoodId) REFERENCES FoodItems(Id)
                    );
                END;";

            await using SqlConnection con = new(_connectionString);
            await using SqlCommand cmd = new(query, con);
            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int> AddAsync(DietPlan plan)
        {
            await CreateTableAsync();

            await using SqlConnection con = new(_connectionString);
            await con.OpenAsync();

            using SqlTransaction transaction = (SqlTransaction)await con.BeginTransactionAsync();

            try
            {
                string planQuery = @"
                    INSERT INTO DietPlans
                    (PlanName, Description, FitnessGoal, EstimatedCalories,
                     ImageUrl, IsCustom, CreatedByUserId)
                    OUTPUT INSERTED.Id
                    VALUES
                    (@PlanName, @Description, @FitnessGoal, @EstimatedCalories,
                     @ImageUrl, @IsCustom, @CreatedByUserId)";

                int planId;

                await using (SqlCommand cmd = new(planQuery, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@PlanName", plan.PlanName);
                    cmd.Parameters.AddWithValue("@Description", plan.Description);
                    cmd.Parameters.AddWithValue("@FitnessGoal", plan.FitnessGoal);
                    cmd.Parameters.AddWithValue("@EstimatedCalories", plan.EstimatedCalories);
                    cmd.Parameters.AddWithValue("@ImageUrl",
                        (object?)plan.ImageUrl ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IsCustom", plan.IsCustom);
                    cmd.Parameters.AddWithValue("@CreatedByUserId",
                        (object?)plan.CreatedByUserId ?? DBNull.Value);

                    planId = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                }

                foreach (DietPlanMeal meal in plan.Meals)
                {
                    string mealQuery = @"
                        INSERT INTO DietPlanMeals
                        (DietPlanId, FoodId, MealType, QuantityInGrams)
                        VALUES
                        (@DietPlanId, @FoodId, @MealType, @Quantity)";

                    await using SqlCommand mealCmd =
                        new(mealQuery, con, transaction);

                    mealCmd.Parameters.AddWithValue("@DietPlanId", planId);
                    mealCmd.Parameters.AddWithValue("@FoodId", meal.FoodId);
                    mealCmd.Parameters.AddWithValue("@MealType", meal.MealType);
                    mealCmd.Parameters.AddWithValue("@Quantity", meal.QuantityInGrams);

                    await mealCmd.ExecuteNonQueryAsync();
                }

                await transaction.CommitAsync();
                return planId;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<List<DietPlan>> GetAllAsync()
        {
            await CreateTableAsync();

            List<DietPlan> plans = new();

            string query = "SELECT * FROM DietPlans ORDER BY Id DESC";

            await using SqlConnection con = new(_connectionString);
            await using SqlCommand cmd = new(query, con);

            await con.OpenAsync();
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                plans.Add(new DietPlan
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    PlanName = reader["PlanName"].ToString()!,
                    Description = reader["Description"].ToString()!,
                    FitnessGoal = reader["FitnessGoal"].ToString()!,
                    EstimatedCalories = Convert.ToDecimal(reader["EstimatedCalories"]),
                    ImageUrl = reader["ImageUrl"]?.ToString() ?? "",
                    IsCustom = Convert.ToBoolean(reader["IsCustom"]),
                    CreatedByUserId = reader["CreatedByUserId"] == DBNull.Value
                        ? null
                        : Convert.ToInt32(reader["CreatedByUserId"]),
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                });
            }

            // Load the meals of each plan so the page can show them
            foreach (DietPlan item in plans)
            {
                DietPlan? full = await GetByIdAsync(item.Id);

                if (full != null)
                {
                    item.Meals = full.Meals;
                }
            }

            return plans;
        }

        // Custom plans that one user created (with their meals)
        public async Task<List<DietPlan>> GetByUserAsync(int userId)
        {
            await CreateTableAsync();

            List<int> planIds = new();

            string query = @"
                SELECT Id FROM DietPlans
                WHERE IsCustom = 1 AND CreatedByUserId = @UserId
                ORDER BY Id DESC";

            await using SqlConnection con = new(_connectionString);
            await using SqlCommand cmd = new(query, con);
            cmd.Parameters.AddWithValue("@UserId", userId);

            await con.OpenAsync();
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                planIds.Add(Convert.ToInt32(reader["Id"]));
            }

            List<DietPlan> plans = new();

            foreach (int planId in planIds)
            {
                DietPlan? plan = await GetByIdAsync(planId);

                if (plan != null)
                {
                    plans.Add(plan);
                }
            }

            return plans;
        }

        public async Task<DietPlan?> GetByIdAsync(int id)
        {
            await CreateTableAsync();

            DietPlan? plan = null;

            string planQuery = "SELECT * FROM DietPlans WHERE Id = @Id";

            await using SqlConnection con = new(_connectionString);
            await con.OpenAsync();

            await using (SqlCommand cmd = new(planQuery, con))
            {
                cmd.Parameters.AddWithValue("@Id", id);

                await using SqlDataReader reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    plan = new DietPlan
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        PlanName = reader["PlanName"].ToString()!,
                        Description = reader["Description"].ToString()!,
                        FitnessGoal = reader["FitnessGoal"].ToString()!,
                        EstimatedCalories = Convert.ToDecimal(reader["EstimatedCalories"]),
                        ImageUrl = reader["ImageUrl"]?.ToString() ?? "",
                        IsCustom = Convert.ToBoolean(reader["IsCustom"]),
                        CreatedByUserId = reader["CreatedByUserId"] == DBNull.Value
                            ? null
                            : Convert.ToInt32(reader["CreatedByUserId"]),
                        CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                    };
                }
            }

            if (plan == null)
                return null;

            // Join FoodItems so each meal has the food name and calories
            string mealsQuery = @"
                SELECT m.Id, m.DietPlanId, m.FoodId, m.MealType, m.QuantityInGrams,
                       f.FoodName, f.Category, f.Calories, f.Protein,
                       f.Carbs, f.Fats, f.Fiber, f.Sugar
                FROM DietPlanMeals m
                INNER JOIN FoodItems f ON f.Id = m.FoodId
                WHERE m.DietPlanId = @DietPlanId
                ORDER BY m.Id";

            await using SqlCommand mealsCmd = new(mealsQuery, con);
            mealsCmd.Parameters.AddWithValue("@DietPlanId", id);

            await using SqlDataReader mealsReader = await mealsCmd.ExecuteReaderAsync();

            while (await mealsReader.ReadAsync())
            {
                FoodItem food = new()
                {
                    Id = Convert.ToInt32(mealsReader["FoodId"]),
                    FoodName = mealsReader["FoodName"].ToString()!,
                    Category = mealsReader["Category"].ToString()!,
                    Calories = Convert.ToDecimal(mealsReader["Calories"]),
                    Protein = Convert.ToDecimal(mealsReader["Protein"]),
                    Carbs = Convert.ToDecimal(mealsReader["Carbs"]),
                    Fats = Convert.ToDecimal(mealsReader["Fats"]),
                    Fiber = Convert.ToDecimal(mealsReader["Fiber"]),
                    Sugar = Convert.ToDecimal(mealsReader["Sugar"])
                };

                plan.Meals.Add(new DietPlanMeal
                {
                    Id = Convert.ToInt32(mealsReader["Id"]),
                    DietPlanId = Convert.ToInt32(mealsReader["DietPlanId"]),
                    FoodId = food.Id,
                    MealType = mealsReader["MealType"].ToString()!,
                    QuantityInGrams = Convert.ToDecimal(mealsReader["QuantityInGrams"]),
                    Food = food
                });
            }

            return plan;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            await CreateTableAsync();

            await using SqlConnection con = new(_connectionString);
            await con.OpenAsync();

            using SqlTransaction transaction = (SqlTransaction)await con.BeginTransactionAsync();

            try
            {
                string deleteMeals = "DELETE FROM DietPlanMeals WHERE DietPlanId = @Id";

                await using (SqlCommand cmd = new(deleteMeals, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    await cmd.ExecuteNonQueryAsync();
                }

                string deletePlan = "DELETE FROM DietPlans WHERE Id = @Id";

                int rows;

                await using (SqlCommand cmd = new(deletePlan, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    rows = await cmd.ExecuteNonQueryAsync();
                }

                await transaction.CommitAsync();
                return rows > 0;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        public async Task<bool> UpdateAsync(DietPlan plan)
        {
            await CreateTableAsync();

            string query = @"
        UPDATE DietPlans
        SET PlanName = @PlanName,
            Description = @Description,
            FitnessGoal = @FitnessGoal,
            EstimatedCalories = @EstimatedCalories,
            ImageUrl = @ImageUrl
        WHERE Id = @Id";

            await using SqlConnection con = new(_connectionString);
            await using SqlCommand cmd = new(query, con);

            cmd.Parameters.AddWithValue("@Id", plan.Id);
            cmd.Parameters.AddWithValue("@PlanName", plan.PlanName);
            cmd.Parameters.AddWithValue("@Description", plan.Description);
            cmd.Parameters.AddWithValue("@FitnessGoal", plan.FitnessGoal);
            cmd.Parameters.AddWithValue("@EstimatedCalories", plan.EstimatedCalories);
            cmd.Parameters.AddWithValue("@ImageUrl", (object?)plan.ImageUrl ?? DBNull.Value);

            await con.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }


    }
}
