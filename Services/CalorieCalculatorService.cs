using NutritionCalculatorApp.Models;

namespace NutritionCalculatorApp.Services
{
    // Works out a daily calorie goal from the user's profile.
    //
    // Three simple steps:
    //   1. BMR         = calories the body uses just to stay alive (Mifflin-St Jeor formula)
    //   2. Maintenance = BMR x activity factor (how active the person is)
    //   3. Goal        = Maintenance, then add or remove calories for the fitness goal
    public class CalorieCalculatorService
    {
        // Step 1: BMR using the Mifflin-St Jeor formula
        public decimal CalculateBmr(string gender, int age, decimal heightCm, decimal weightKg)
        {
            // Same formula for everyone, except the last number
            decimal bmr = (10m * weightKg) + (6.25m * heightCm) - (5m * age);

            if (gender == "Female")
            {
                bmr = bmr - 161m;
            }
            else
            {
                bmr = bmr + 5m;
            }

            return bmr;
        }

        // Step 2: the activity factor, based on how active the person is
        public decimal GetActivityFactor(string activityLevel)
        {
            if (activityLevel == "Sedentary")
                return 1.2m;

            if (activityLevel == "Lightly Active")
                return 1.375m;

            if (activityLevel == "Moderately Active")
                return 1.55m;

            if (activityLevel == "Very Active")
                return 1.725m;

            if (activityLevel == "Extra Active")
                return 1.9m;

            // If nothing was chosen, use the lowest value
            return 1.2m;
        }

        // Maintenance = calories needed to keep the current weight
        public decimal CalculateMaintenance(UserProfile profile)
        {
            decimal bmr = CalculateBmr(
                profile.Gender,
                profile.Age,
                profile.HeightCm,
                profile.WeightKg);

            return bmr * GetActivityFactor(profile.ActivityLevel);
        }

        // Step 3: the daily calorie goal for the fitness goal
        public decimal CalculateGoalCalories(UserProfile profile)
        {
            decimal maintenance = CalculateMaintenance(profile);
            decimal goal = maintenance;

            if (profile.FitnessGoal == "Weight Loss")
            {
                // About 500 kcal less per day loses roughly half a kilo a week
                goal = maintenance - 500m;
            }
            else if (profile.FitnessGoal == "Muscle Gain")
            {
                // A small surplus gives the body extra energy to build muscle
                goal = maintenance + 300m;
            }

            // Round to a whole number of calories
            return Math.Round(goal, 0);
        }
    }
}
