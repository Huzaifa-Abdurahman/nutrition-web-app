namespace NutritionCalculatorApp.Services
{
    // One food row that the page shows
    public class UsdaFood
    {
        public string Name { get; set; } = "";
        public string Brand { get; set; } = "";
        public string DataType { get; set; } = "";
        public decimal Calories { get; set; }
        public decimal Protein { get; set; }
        public decimal Carbs { get; set; }
        public decimal Fat { get; set; }
        public decimal Fiber { get; set; }
        public decimal Sugar { get; set; }
    }

    // Searches the USDA FoodData Central database
    public class FoodDataService
    {
        private readonly HttpClient _http;
        private readonly string _apiKey;

        public FoodDataService(HttpClient http, IConfiguration configuration)
        {
            _http = http;

            // Put your own free key in appsettings.json.
            // DEMO_KEY works for testing but has a low limit.
            _apiKey = configuration["FoodDataCentral:ApiKey"] ?? "DEMO_KEY";
        }

        public async Task<List<UsdaFood>> SearchAsync(string text)
        {
            string url = "https://api.nal.usda.gov/fdc/v1/foods/search"
                + "?api_key=" + _apiKey
                + "&pageSize=15"
                + "&query=" + Uri.EscapeDataString(text);

            UsdaSearchResponse? response =
                await _http.GetFromJsonAsync<UsdaSearchResponse>(url);

            List<UsdaFood> foods = new();

            if (response == null)
                return foods;

            foreach (UsdaRawFood raw in response.Foods)
            {
                foods.Add(new UsdaFood
                {
                    Name = raw.Description,
                    Brand = raw.BrandOwner ?? "",
                    DataType = raw.DataType ?? "",

                    // Branded and other foods use different nutrient numbers
                    Calories = FindValue(raw, "208", "1008"),
                    Protein = FindValue(raw, "203", "1003"),
                    Carbs = FindValue(raw, "205", "1005"),
                    Fat = FindValue(raw, "204", "1004"),
                    Fiber = FindValue(raw, "291", "1079"),
                    Sugar = FindValue(raw, "269", "1063", "2000")
                });
            }

            return foods;
        }

        // Finds one nutrient value by its number
        private static decimal FindValue(UsdaRawFood food, params string[] numbers)
        {
            foreach (UsdaRawNutrient nutrient in food.FoodNutrients)
            {
                if (nutrient.NutrientNumber != null &&
                    numbers.Contains(nutrient.NutrientNumber))
                {
                    return nutrient.Value ?? 0;
                }
            }

            return 0;
        }
    }

    // These classes match the JSON that the USDA sends back.
    // Only the fields we use are listed.
    public class UsdaSearchResponse
    {
        public List<UsdaRawFood> Foods { get; set; } = new();
    }

    public class UsdaRawFood
    {
        public string Description { get; set; } = "";
        public string? DataType { get; set; }
        public string? BrandOwner { get; set; }
        public List<UsdaRawNutrient> FoodNutrients { get; set; } = new();
    }

    public class UsdaRawNutrient
    {
        public string? NutrientNumber { get; set; }
        public decimal? Value { get; set; }
    }
}
