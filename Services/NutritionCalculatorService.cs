using NutritionCalculatorApp.Models;

namespace NutritionCalculatorApp.Services
{
    public class NutritionCalculatorService
    {
        public decimal CalculateNutrient(
            decimal valuePer100g,
            decimal quantityInGrams)
        {
            return valuePer100g * quantityInGrams / 100m;
        }

        public decimal CalculateCalories(FoodItem food, decimal quantityInGrams)
        {
            return CalculateNutrient(food.Calories, quantityInGrams);
        }

        public decimal CalculateProtein(FoodItem food, decimal quantityInGrams)
        {
            return CalculateNutrient(food.Protein, quantityInGrams);
        }

        public decimal CalculateCarbs(FoodItem food, decimal quantityInGrams)
        {
            return CalculateNutrient(food.Carbs, quantityInGrams);
        }

        public decimal CalculateFats(FoodItem food, decimal quantityInGrams)
        {
            return CalculateNutrient(food.Fats, quantityInGrams);
        }

        public decimal CalculateFiber(FoodItem food, decimal quantityInGrams)
        {
            return CalculateNutrient(food.Fiber, quantityInGrams);
        }

        public decimal CalculateSugar(FoodItem food, decimal quantityInGrams)
        {
            return CalculateNutrient(food.Sugar, quantityInGrams);
        }

        public decimal CalculateTotalCalories(IEnumerable<FoodDiaryEntry> entries)
        {
            return entries
                .Where(e => e.Food != null)
                .Sum(e => CalculateCalories(e.Food!, e.QuantityInGrams));
        }

        public decimal CalculateTotalProtein(IEnumerable<FoodDiaryEntry> entries)
        {
            return entries
                .Where(e => e.Food != null)
                .Sum(e => CalculateProtein(e.Food!, e.QuantityInGrams));
        }

        public decimal CalculateTotalCarbs(IEnumerable<FoodDiaryEntry> entries)
        {
            return entries
                .Where(e => e.Food != null)
                .Sum(e => CalculateCarbs(e.Food!, e.QuantityInGrams));
        }

        public decimal CalculateTotalFats(IEnumerable<FoodDiaryEntry> entries)
        {
            return entries
                .Where(e => e.Food != null)
                .Sum(e => CalculateFats(e.Food!, e.QuantityInGrams));
        }
    }
}
