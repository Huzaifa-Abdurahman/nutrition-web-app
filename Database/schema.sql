-- =====================================================================
-- Nutrition Calculator - database tables
-- Database name: NutritionCalculatorDB (SQL Server Express)
--
-- HOW THE TABLES CONNECT (relationships)
--   Users       1 ---- 1   UserProfiles        one profile per user
--   Users       1 ---- *   FoodDiaryEntries    a user has many diary rows
--   FoodItems   1 ---- *   FoodDiaryEntries    one food is in many diary rows
--   Users       1 ---- *   DietPlans           a user can make many plans
--   DietPlans   1 ---- *   DietPlanMeals       a plan has many meals
--   FoodItems   1 ---- *   DietPlanMeals       one food is in many meals
--   Users       1 ---- *   Messages            a user sends many messages
--   Users       1 ---- *   Messages            a user receives many messages
--
-- LOGIN AS USER OR NUTRITION
--   Both kinds of account live in the Users table.
--   The Role column says which one it is: 'User' or 'Nutrition'.
-- =====================================================================

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;


-- 1. Users: every account (user or nutrition expert)
IF OBJECT_ID('Users', 'U') IS NULL
BEGIN
    CREATE TABLE Users
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(150) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(500) NOT NULL,
        Role NVARCHAR(30) NOT NULL DEFAULT 'User',   -- 'User' or 'Nutrition'
        AuthProvider NVARCHAR(30) NULL,
        ExternalProviderId NVARCHAR(200) NULL,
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
        WHERE AuthProvider IS NOT NULL AND ExternalProviderId IS NOT NULL
    ');
END;


-- 2. UserProfiles: one row per user (gender, age, height, weight, goal)
IF OBJECT_ID('UserProfiles', 'U') IS NULL
BEGIN
    CREATE TABLE UserProfiles
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL UNIQUE,                  -- one profile per user
        Gender NVARCHAR(10) NOT NULL DEFAULT 'Male', -- 'Male' or 'Female' (used by the calorie formula)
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


-- 3. FoodItems: the food list (can also be filled from the USDA search)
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


-- 4. FoodDiaryEntries: what a user ate on a day
IF OBJECT_ID('FoodDiaryEntries', 'U') IS NULL
BEGIN
    CREATE TABLE FoodDiaryEntries
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,                         -- which user
        FoodId INT NOT NULL,                         -- which food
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


-- 5. DietPlans: a diet plan made by a user (or a ready-made one)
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
        CreatedByUserId INT NULL,                    -- who made it
        CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_DietPlans_Users
            FOREIGN KEY (CreatedByUserId) REFERENCES Users(Id)
    );
END;


-- 6. DietPlanMeals: the foods inside a diet plan
IF OBJECT_ID('DietPlanMeals', 'U') IS NULL
BEGIN
    CREATE TABLE DietPlanMeals
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        DietPlanId INT NOT NULL,                     -- which plan
        FoodId INT NOT NULL,                         -- which food
        MealType NVARCHAR(30) NOT NULL,
        QuantityInGrams DECIMAL(10,2) NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_DietPlanMeals_Plans
            FOREIGN KEY (DietPlanId) REFERENCES DietPlans(Id),
        CONSTRAINT FK_DietPlanMeals_Foods
            FOREIGN KEY (FoodId) REFERENCES FoodItems(Id)
    );
END;


-- 7. Messages: the chat between a nutrition expert and a user
--    SenderId and ReceiverId both point to Users, so one table
--    holds every message in both directions.
IF OBJECT_ID('Messages', 'U') IS NULL
BEGIN
    CREATE TABLE Messages
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        SenderId INT NOT NULL,                       -- who wrote it
        ReceiverId INT NOT NULL,                     -- who gets it
        MessageText NVARCHAR(1000) NOT NULL,
        SentAt DATETIME2 NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_Messages_Sender
            FOREIGN KEY (SenderId) REFERENCES Users(Id),
        CONSTRAINT FK_Messages_Receiver
            FOREIGN KEY (ReceiverId) REFERENCES Users(Id)
    );
END;
