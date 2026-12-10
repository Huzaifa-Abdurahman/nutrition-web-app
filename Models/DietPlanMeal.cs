
using System.ComponentModel.DataAnnotations;

namespace NutritionCalculatorApp.Models
{
    public class DietPlanMeal : BaseEntity
    {
        [Required]
        public int DietPlanId { get; set; }

        [Required]
        public int FoodId { get; set; }

        [Required(ErrorMessage = "Please select a meal type")]
        public string MealType { get; set; } = string.Empty;

        [Range(1, 10000, ErrorMessage = "Enter a valid quantity")]
        public decimal QuantityInGrams { get; set; }

        // Related food information
        public FoodItem? Food { get; set; }
    }
}
