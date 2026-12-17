-- =====================================================================
-- Ready-made diet plans (the plans shown on the Diet Plans page)
--
-- Run this AFTER seed_foods.sql, because every meal looks up its food
-- by name in the FoodItems table.
--
-- It is safe to run again: a plan is only added if its name is new.
-- At the end, each plan's calories are added up from its meals.
-- =====================================================================


-- Plan 1: Weight Loss
IF NOT EXISTS (SELECT 1 FROM DietPlans WHERE PlanName = 'Weight Loss Plan')
BEGIN
    INSERT INTO DietPlans
        (PlanName, Description, FitnessGoal, EstimatedCalories, ImageUrl, IsCustom, CreatedByUserId)
    VALUES
        ('Weight Loss Plan',
         'A lower calorie day with lots of vegetables, lean protein and fruit.',
         'Weight Loss', 0, 'images/meals/default.jpg', 0, NULL);

    DECLARE @WeightLossId INT = SCOPE_IDENTITY();

    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @WeightLossId, Id, 'Breakfast', 40  FROM FoodItems WHERE FoodName = 'Oats (dry)';
    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @WeightLossId, Id, 'Breakfast', 150 FROM FoodItems WHERE FoodName = 'Greek yogurt (plain)';
    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @WeightLossId, Id, 'Breakfast', 100 FROM FoodItems WHERE FoodName = 'Banana';

    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @WeightLossId, Id, 'Lunch', 150 FROM FoodItems WHERE FoodName = 'Chicken breast (cooked)';
    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @WeightLossId, Id, 'Lunch', 150 FROM FoodItems WHERE FoodName = 'Broccoli (cooked)';
    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @WeightLossId, Id, 'Lunch', 100 FROM FoodItems WHERE FoodName = 'Brown rice (cooked)';

    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @WeightLossId, Id, 'Snacks', 150 FROM FoodItems WHERE FoodName = 'Apple';

    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @WeightLossId, Id, 'Dinner', 150 FROM FoodItems WHERE FoodName = 'Salmon (cooked)';
    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @WeightLossId, Id, 'Dinner', 100 FROM FoodItems WHERE FoodName = 'Spinach (raw)';
    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @WeightLossId, Id, 'Dinner', 150 FROM FoodItems WHERE FoodName = 'Sweet potato (baked)';
END;


-- Plan 2: Muscle Gain
IF NOT EXISTS (SELECT 1 FROM DietPlans WHERE PlanName = 'Muscle Gain Plan')
BEGIN
    INSERT INTO DietPlans
        (PlanName, Description, FitnessGoal, EstimatedCalories, ImageUrl, IsCustom, CreatedByUserId)
    VALUES
        ('Muscle Gain Plan',
         'More protein and energy-rich foods to help build muscle.',
         'Muscle Gain', 0, 'images/meals/default.jpg', 0, NULL);

    DECLARE @MuscleGainId INT = SCOPE_IDENTITY();

    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @MuscleGainId, Id, 'Breakfast', 80  FROM FoodItems WHERE FoodName = 'Oats (dry)';
    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @MuscleGainId, Id, 'Breakfast', 150 FROM FoodItems WHERE FoodName = 'Egg (whole, raw)';
    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @MuscleGainId, Id, 'Breakfast', 250 FROM FoodItems WHERE FoodName = 'Whole milk';

    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @MuscleGainId, Id, 'Lunch', 150 FROM FoodItems WHERE FoodName = 'Lean ground beef (cooked)';
    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @MuscleGainId, Id, 'Lunch', 250 FROM FoodItems WHERE FoodName = 'White rice (cooked)';
    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @MuscleGainId, Id, 'Lunch', 100 FROM FoodItems WHERE FoodName = 'Broccoli (cooked)';

    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @MuscleGainId, Id, 'Snacks', 40  FROM FoodItems WHERE FoodName = 'Peanut butter';
    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @MuscleGainId, Id, 'Snacks', 120 FROM FoodItems WHERE FoodName = 'Banana';

    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @MuscleGainId, Id, 'Dinner', 180 FROM FoodItems WHERE FoodName = 'Salmon (cooked)';
    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @MuscleGainId, Id, 'Dinner', 200 FROM FoodItems WHERE FoodName = 'Pasta (cooked)';
    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @MuscleGainId, Id, 'Dinner', 100 FROM FoodItems WHERE FoodName = 'Spinach (raw)';
END;


-- Plan 3: Healthy Living
IF NOT EXISTS (SELECT 1 FROM DietPlans WHERE PlanName = 'Healthy Living Plan')
BEGIN
    INSERT INTO DietPlans
        (PlanName, Description, FitnessGoal, EstimatedCalories, ImageUrl, IsCustom, CreatedByUserId)
    VALUES
        ('Healthy Living Plan',
         'A balanced day with whole grains, beans, fruit and vegetables.',
         'Healthy Living', 0, 'images/meals/default.jpg', 0, NULL);

    DECLARE @HealthyId INT = SCOPE_IDENTITY();

    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @HealthyId, Id, 'Breakfast', 200 FROM FoodItems WHERE FoodName = 'Greek yogurt (plain)';
    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @HealthyId, Id, 'Breakfast', 100 FROM FoodItems WHERE FoodName = 'Strawberries';
    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @HealthyId, Id, 'Breakfast', 40  FROM FoodItems WHERE FoodName = 'Oats (dry)';

    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @HealthyId, Id, 'Lunch', 150 FROM FoodItems WHERE FoodName = 'Quinoa (cooked)';
    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @HealthyId, Id, 'Lunch', 100 FROM FoodItems WHERE FoodName = 'Chickpeas (cooked)';
    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @HealthyId, Id, 'Lunch', 100 FROM FoodItems WHERE FoodName = 'Cucumber (raw)';
    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @HealthyId, Id, 'Lunch', 100 FROM FoodItems WHERE FoodName = 'Tomato (raw)';

    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @HealthyId, Id, 'Snacks', 30  FROM FoodItems WHERE FoodName = 'Almonds';
    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @HealthyId, Id, 'Snacks', 150 FROM FoodItems WHERE FoodName = 'Orange';

    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @HealthyId, Id, 'Dinner', 150 FROM FoodItems WHERE FoodName = 'Tofu (firm)';
    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @HealthyId, Id, 'Dinner', 150 FROM FoodItems WHERE FoodName = 'Broccoli (cooked)';
    INSERT INTO DietPlanMeals (DietPlanId, FoodId, MealType, QuantityInGrams)
    SELECT @HealthyId, Id, 'Dinner', 150 FROM FoodItems WHERE FoodName = 'Sweet potato (baked)';
END;


-- Add up each ready-made plan's calories from its meals.
-- Calories per 100 g x grams / 100, the same formula the app uses.
UPDATE DietPlans
SET EstimatedCalories = (
    SELECT SUM(f.Calories * m.QuantityInGrams / 100)
    FROM DietPlanMeals m
    INNER JOIN FoodItems f ON f.Id = m.FoodId
    WHERE m.DietPlanId = DietPlans.Id)
WHERE IsCustom = 0;
