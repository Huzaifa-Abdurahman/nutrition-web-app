
using System.ComponentModel.DataAnnotations;

namespace NutritionCalculatorApp.Models
{
    public class FoodDiaryEntry : BaseEntity
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public int FoodId { get; set; }

        [Required(ErrorMessage = "Please select a meal type")]
        public string MealType { get; set; } = string.Empty;

        [Range(1, 10000, ErrorMessage = "Enter a valid quantity")]
        public decimal QuantityInGrams { get; set; }

        public DateTime EntryDate { get; set; } = DateTime.Today;

        // Related food information
        public FoodItem? Food { get; set; }
    }
}
