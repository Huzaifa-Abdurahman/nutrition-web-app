-- =====================================================================
-- Starter food list (40 foods, values per 100 g from the USDA database)
--
-- Run this first, before seed_diet_plans.sql.
-- It is safe to run again: a food is only added if its name is new.
-- Photos: see wwwroot/images/foods/CREDITS.txt for the photo licenses.
-- =====================================================================

IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Chicken breast (cooked)')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Chicken breast (cooked)', N'Meat', 197.00, 29.80, 0.00, 7.78, 0.00, 0.00, N'images/foods/default.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Lean ground beef (cooked)')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Lean ground beef (cooked)', N'Meat', 214.00, 26.60, 0.00, 11.10, 0.00, 0.00, N'images/foods/lean-ground-beef-cooked.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Turkey breast (cooked)')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Turkey breast (cooked)', N'Meat', 147.00, 30.10, 0.00, 2.08, 0.00, 0.00, N'images/foods/turkey-breast-cooked.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Salmon (cooked)')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Salmon (cooked)', N'Seafood', 206.00, 22.10, 0.00, 12.40, 0.00, 0.00, N'images/foods/salmon-cooked.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Tuna (canned in water)')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Tuna (canned in water)', N'Seafood', 90.00, 19.00, 0.08, 0.94, 0.00, 0.00, N'images/foods/tuna-canned-in-water.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Egg (whole, raw)')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Egg (whole, raw)', N'Other', 143.00, 12.60, 0.72, 9.51, 0.00, 0.37, N'images/foods/egg-whole-raw.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Tofu (firm)')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Tofu (firm)', N'Other', 144.00, 17.30, 2.78, 8.72, 2.30, 0.00, N'images/foods/tofu-firm.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Lentils (cooked)')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Lentils (cooked)', N'Other', 114.00, 9.02, 19.50, 0.38, 7.90, 1.80, N'images/foods/lentils-cooked.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Black beans (cooked)')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Black beans (cooked)', N'Other', 132.00, 8.86, 23.70, 0.54, 8.70, 0.32, N'images/foods/black-beans-cooked.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Greek yogurt (plain)')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Greek yogurt (plain)', N'Dairy', 61.00, 10.30, 3.64, 0.37, 0.00, 0.00, N'images/foods/greek-yogurt-plain.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Cottage cheese (low fat)')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Cottage cheese (low fat)', N'Dairy', 72.00, 12.40, 2.72, 1.02, 0.00, 2.72, N'images/foods/cottage-cheese-low-fat.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Whole milk')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Whole milk', N'Dairy', 60.00, 3.27, 4.63, 3.20, 0.00, 0.00, N'images/foods/whole-milk.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Cheddar cheese')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Cheddar cheese', N'Dairy', 408.00, 23.30, 2.44, 34.00, 0.00, 0.00, N'images/foods/cheddar-cheese.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Butter')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Butter', N'Dairy', 717.00, 0.85, 0.06, 81.10, 0.00, 0.06, N'images/foods/butter.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'White rice (cooked)')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'White rice (cooked)', N'Grains', 123.00, 2.91, 26.00, 0.37, 0.90, 0.11, N'images/foods/white-rice-cooked.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Pasta (cooked)')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Pasta (cooked)', N'Grains', 157.00, 5.80, 30.60, 0.93, 1.80, 0.56, N'images/foods/pasta-cooked.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Quinoa (cooked)')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Quinoa (cooked)', N'Grains', 120.00, 4.40, 21.30, 1.92, 2.80, 0.87, N'images/foods/quinoa-cooked.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Baked potato')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Baked potato', N'Vegetables', 93.00, 2.50, 21.20, 0.13, 2.20, 1.18, N'images/foods/baked-potato.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Sweet potato (baked)')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Sweet potato (baked)', N'Vegetables', 100.00, 1.71, 23.40, 0.12, 1.80, 0.00, N'images/foods/sweet-potato-baked.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Broccoli (cooked)')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Broccoli (cooked)', N'Vegetables', 35.00, 2.38, 7.18, 0.41, 3.30, 1.39, N'images/foods/broccoli-cooked.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Spinach (raw)')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Spinach (raw)', N'Vegetables', 23.00, 2.86, 3.63, 0.39, 2.20, 0.42, N'images/foods/spinach-raw.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Carrots (raw)')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Carrots (raw)', N'Vegetables', 41.00, 0.93, 9.58, 0.24, 2.80, 4.74, N'images/foods/carrots-raw.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Tomato (raw)')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Tomato (raw)', N'Vegetables', 18.00, 0.88, 3.89, 0.20, 1.20, 2.63, N'images/foods/tomato-raw.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Cucumber (raw)')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Cucumber (raw)', N'Vegetables', 10.00, 0.59, 2.16, 0.16, 0.70, 1.38, N'images/foods/cucumber-raw.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Banana')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Banana', N'Fruits', 89.00, 1.09, 22.80, 0.33, 2.60, 12.20, N'images/foods/banana.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Strawberries')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Strawberries', N'Fruits', 32.00, 0.67, 7.68, 0.30, 2.00, 4.89, N'images/foods/strawberries.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Avocado')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Avocado', N'Fruits', 167.00, 1.96, 8.64, 15.40, 6.80, 0.30, N'images/foods/avocado.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Peanut butter')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Peanut butter', N'Snacks', 520.00, 25.90, 35.60, 34.00, 5.20, 9.28, N'images/foods/peanut-butter.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Walnuts')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Walnuts', N'Snacks', 654.00, 15.20, 13.70, 65.20, 6.70, 2.61, N'images/foods/walnuts.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Olive oil')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Olive oil', N'Other', 884.00, 0.00, 0.00, 100.00, 0.00, 0.00, N'images/foods/olive-oil.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Honey')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Honey', N'Snacks', 304.00, 0.30, 82.40, 0.00, 0.20, 82.10, N'images/foods/honey.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Chickpeas (cooked)')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Chickpeas (cooked)', N'Other', 164.00, 8.86, 27.40, 2.59, 7.60, 4.80, N'images/foods/chickpeas-cooked.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Brown rice (cooked)')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Brown rice (cooked)', N'Grains', 123.00, 2.74, 25.60, 0.97, 1.60, 0.24, N'images/foods/brown-rice-cooked.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Whole wheat bread')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Whole wheat bread', N'Grains', 252.00, 12.40, 42.70, 3.50, 6.00, 4.34, N'images/foods/whole-wheat-bread.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Apple')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Apple', N'Fruits', 48.00, 0.27, 12.80, 0.13, 1.30, 10.10, N'images/foods/apple.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Orange')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Orange', N'Fruits', 47.00, 0.91, 11.80, 0.15, 2.00, 0.00, N'images/foods/orange.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Blueberries')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Blueberries', N'Fruits', 57.00, 0.74, 14.50, 0.33, 2.40, 9.96, N'images/foods/blueberries.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Grapes')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Grapes', N'Fruits', 69.00, 0.72, 18.10, 0.16, 0.90, 15.50, N'images/foods/grapes.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Almonds')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Almonds', N'Snacks', 579.00, 21.20, 21.60, 49.90, 12.50, 4.35, N'images/foods/almonds.jpg');
IF NOT EXISTS (SELECT 1 FROM FoodItems WHERE FoodName = N'Oats (dry)')
    INSERT INTO FoodItems (FoodName, Category, Calories, Protein, Carbs, Fats, Fiber, Sugar, ImageUrl)
    VALUES (N'Oats (dry)', N'Grains', 379.00, 13.20, 67.70, 6.52, 10.10, 0.99, N'images/foods/oats-dry.jpg');
