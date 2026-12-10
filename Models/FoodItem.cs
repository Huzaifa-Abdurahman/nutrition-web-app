
using System.ComponentModel.DataAnnotations;

namespace NutritionCalculatorApp.Models
{
    public class FoodItem : BaseEntity
    {
        [Required(ErrorMessage = "Food name is required")]
        [StringLength(100)]
        public string FoodName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Select food category")]
        public string Category { get; set; } = string.Empty;

        [Range(0, 10000)]
        public decimal Calories { get; set; }

        [Range(0, 1000)]
        public decimal Protein { get; set; }

        [Range(0, 1000)]
        public decimal Carbs { get; set; }

        [Range(0, 1000)]
        public decimal Fats { get; set; }

        [Range(0, 1000)]
        public decimal Fiber { get; set; }

        [Range(0, 1000)]
        public decimal Sugar { get; set; }

        public string ImageUrl { get; set; } =
            "images/foods/default.jpg";
    }
}
