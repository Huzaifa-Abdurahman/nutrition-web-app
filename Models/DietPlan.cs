
using System.ComponentModel.DataAnnotations;

namespace NutritionCalculatorApp.Models
{
    public class DietPlan : BaseEntity
    {
        [Required(ErrorMessage = "Plan name is required")]
        [StringLength(100)]
        public string PlanName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Select a fitness goal")]
        public string FitnessGoal { get; set; } = string.Empty;

        public decimal EstimatedCalories { get; set; }

        public string ImageUrl { get; set; } =
            "images/meals/default.jpg";

        // False = Pre-designed plan
        // True = Custom user plan
        public bool IsCustom { get; set; }

        // User who created the custom plan
        // Null for admin-created plans
        public int? CreatedByUserId { get; set; }

        // All meals included in this plan
        public List<DietPlanMeal> Meals { get; set; } = new();
    }
}
