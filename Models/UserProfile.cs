
using System.ComponentModel.DataAnnotations;

namespace NutritionCalculatorApp.Models
{
    public class UserProfile : BaseEntity
    {
        [Required]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Please select your gender")]
        public string Gender { get; set; } = "Male";

        [Range(13, 100, ErrorMessage = "Age must be between 13 and 100")]
        public int Age { get; set; }

        [Range(50, 250, ErrorMessage = "Height must be between 50 and 250 cm")]
        public decimal HeightCm { get; set; }

        [Range(20, 300, ErrorMessage = "Weight must be between 20 and 300 kg")]
        public decimal WeightKg { get; set; }

        [Required(ErrorMessage = "Please select activity level")]
        public string ActivityLevel { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select fitness goal")]
        public string FitnessGoal { get; set; } = string.Empty;
    }
}
