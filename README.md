<p align="center">
  <img src="wwwroot/images/banners/nutrition-bowl.jpg" alt="A healthy bowl with chicken, quinoa, avocado and vegetables" width="100%" />
</p>

<p align="center">
  <img src="wwwroot/images/logo/logo-cropped.png" alt="App logo" width="90" />
</p>

<h1 align="center">Nutrition Calculator</h1>

<p align="center">
  <b>Count calories, log your meals, plan your diet and reach your goal.</b>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 10" />
  <img src="https://img.shields.io/badge/Blazor-Server-5C2D91?style=for-the-badge&logo=dotnet&logoColor=white" alt="Blazor Server" />
  <img src="https://img.shields.io/badge/C%23-Language-239120?style=for-the-badge&logo=csharp&logoColor=white" alt="C#" />
  <img src="https://img.shields.io/badge/SQL%20Server-Express-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white" alt="SQL Server" />
  <img src="https://img.shields.io/badge/Bootstrap-5-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white" alt="Bootstrap 5" />
</p>

<p align="center">
  <a href="#-features">Features</a> ·
  <a href="#-how-it-works">How it works</a> ·
  <a href="#-the-calorie-maths">Calorie maths</a> ·
  <a href="#-database">Database</a> ·
  <a href="#-getting-started">Getting started</a> ·
  <a href="#-project-structure">Project structure</a> ·
  <a href="#-credits">Credits</a>
</p>

---

## ✨ Features

The app has three kinds of accounts. Anyone can browse the public pages, and sign-in unlocks the rest.

| Area | What you can do |
| --- | --- |
| 🏠 **Home** | Start page with a short tour of every tool. |
| 🔎 **Foods** | Search 40 starter foods, or search the USDA FoodData Central database and save any result to your own list. |
| 🧮 **Nutrition calculator** | Pick a food, type a portion in grams, and see calories, protein, carbs and fat for that portion. |
| 📊 **Dashboard** | Today's calories eaten, your daily goal, calories left (or over), a progress bar and nutrient bars. |
| 📓 **Food diary** | Log what you eat, then edit or delete entries. Daily totals update straight away. |
| 🥗 **Diet plans** | Three ready-made full-day plans: Weight Loss, Muscle Gain and Healthy Living. |
| 🛠️ **My plans** | Build your own plan from foods and portions. Calories add up automatically. Save, view and delete plans. |
| 👤 **Profile** | Gender, age, height, weight, activity level and fitness goal. Saving shows your daily calorie goal. |
| 💬 **Chat** | Users and Nutrition experts can message each other. |
| 🔐 **Sign-in** | Register with an email and password, or continue with Google. |
| 🛡️ **Admin** | A separate page (`/adminonly`) to add, edit and delete foods. It has its own admin login. |

**Account types:**
- **User:** tracks their own food, plans and goal.
- **Nutrition expert:** answers user questions in Chat.

---

## 🧭 How it works

```
 Browser  ──SignalR──▶  Blazor pages  ──calls──▶  C# services  ──SQL──▶  SQL Server
 (your screen)         (.razor files)           (one per feature)        (NutritionCalculatorDB)
                             │                          │
                             ├──▶ Google sign-in         └──▶ USDA FoodData Central API
                             │    (optional)                  (food search)
```

- **Blazor Server** runs the page logic on the server. The browser shows the result and sends clicks back over a live SignalR connection.
- **Services** hold the database code. Each feature has one service, such as `FoodDiaryService` for the diary.
- **SQL** is written by hand (no Entity Framework), so you can read exactly what runs.
- **The database tables** are created automatically the first time a service needs them.

---

## 🧮 The calorie maths

The calculator uses two simple, well-known formulas. Nothing advanced.

**Step 1: BMR** (calories your body burns at rest), using the Mifflin-St Jeor formula:

| Gender | Formula |
| --- | --- |
| Male | `BMR = 10 × weight (kg) + 6.25 × height (cm) − 5 × age + 5` |
| Female | `BMR = 10 × weight (kg) + 6.25 × height (cm) − 5 × age − 161` |

**Step 2: Maintenance** (calories to stay at the same weight):

`Maintenance = BMR × activity factor`

| Activity level | Factor |
| --- | --- |
| Sedentary | 1.2 |
| Lightly Active | 1.375 |
| Moderately Active | 1.55 |
| Very Active | 1.725 |
| Extra Active | 1.9 |

**Step 3: Daily goal** (what you aim for each day):

| Fitness goal | Daily goal |
| --- | --- |
| Weight Loss | Maintenance − 500 kcal |
| Muscle Gain | Maintenance + 300 kcal |
| Healthy Living | Maintenance |

**Example:** a male, 70 kg, 175 cm, 25 years old, Moderately Active:
- BMR = 10×70 + 6.25×175 − 5×25 + 5 = **1673.75**
- Maintenance = 1673.75 × 1.55 = **2594 kcal**
- Weight Loss goal = **2094 kcal**, Muscle Gain goal = **2894 kcal**

The app rounds the final goal to a whole number.

**Food values:** USDA values are per 100 g. For a portion of *N* grams, the app uses `value × N ÷ 100`. For example, 150 g of a food with 89 kcal per 100 g gives 89 × 150 ÷ 100 = **133.5 kcal**.

---

## 🗃️ Database

The database is **NutritionCalculatorDB** on SQL Server Express. The main tables are:

```mermaid
erDiagram
    Users ||--o| UserProfiles : "has"
    Users ||--o{ FoodDiaryEntries : "logs"
    FoodItems ||--o{ FoodDiaryEntries : "is eaten in"
    Users |o--o{ DietPlans : "creates custom"
    DietPlans ||--o{ DietPlanMeals : "contains"
    FoodItems ||--o{ DietPlanMeals : "is used in"
    Users ||--o{ Messages : "sends"
    Users ||--o{ Messages : "receives"
```

- `Database/schema.sql` describes every table and how they connect.
- `Database/seed_foods.sql` adds the 40 starter foods.
- `Database/seed_diet_plans.sql` adds the three ready-made diet plans. Run it after the foods script, because each meal looks up its food by name.

---

## 🚀 Getting started

### What you need
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server Express running as `localhost\SQLEXPRESS` (Windows authentication)
- Optional: a free [USDA FoodData Central](https://fdc.nal.usda.gov/) API key

### 1. Clone the project
```powershell
git clone https://github.com/Huzaifa-Abdurahman/nutrition-web-app.git
cd nutrition-web-app
```

### 2. Create the empty database
```powershell
sqlcmd -S localhost\SQLEXPRESS -E -Q "CREATE DATABASE NutritionCalculatorDB"
```

### 3. (Optional) Add the starter foods and diet plans
Start the app once first (step 5) so the tables exist. Then run:
```powershell
sqlcmd -S localhost\SQLEXPRESS -E -d NutritionCalculatorDB -i Database\seed_foods.sql
sqlcmd -S localhost\SQLEXPRESS -E -d NutritionCalculatorDB -i Database\seed_diet_plans.sql
```

### 4. (Optional) Set your USDA API key
The app works without a key by using `DEMO_KEY`, but that key has strict limits. Set your own key as an environment variable, so it never goes into the code:
```powershell
# For this terminal session only
$env:FoodDataCentral__ApiKey = "your-key-here"

# Or saved for your Windows user (open a new terminal afterwards)
setx FoodDataCentral__ApiKey "your-key-here"
```

### 5. Run the app
```powershell
dotnet run --launch-profile http
```
Open **http://localhost:5099** in your browser.

<details>
<summary><b>🔑 Optional: turn on "Continue with Google"</b></summary>

1. Create an OAuth client in the [Google Cloud Console](https://console.cloud.google.com/).
2. Add this redirect URI: `http://localhost:5099/signin-google`
3. Save the Client ID and Client Secret in the user secrets store (the project already has a `UserSecretsId`):
   ```powershell
   dotnet user-secrets set "Authentication:Google:ClientId" "your-client-id"
   dotnet user-secrets set "Authentication:Google:ClientSecret" "your-client-secret"
   ```

Without these values the app still runs. The Google button just shows a "not configured" message.

</details>

---

## 📁 Project structure

```
Nutritionapp/
├── Components/
│   ├── Layout/        Menu bar and page layout
│   ├── Pages/         One .razor file for each page
│   └── Shared/        Reusable parts (avatar, page hero, loading bar)
├── Database/          schema.sql and the two seed scripts
├── Models/            C# classes for each table
├── Services/          Database code, one service per feature
├── wwwroot/           Images, CSS and the favicon
├── Program.cs         App startup and sign-in setup
└── appsettings.json   Connection string and USDA key setting
```

---

## 🧰 Built with

- **ASP.NET Core 10** with **Blazor Server** (interactive server components)
- **C#** with **Microsoft.Data.SqlClient** for database access
- **SQL Server Express** for storage
- **Bootstrap 5** plus a custom green theme (`wwwroot/css/nutrition-theme.css`)
- **USDA FoodData Central API** for real food nutrition data

---

## ⚠️ Known limits

- The Google sign-in button needs your own Google credentials to work.
- One starter food (chicken breast) still uses a placeholder photo.
- The repository has no automated test project yet. Features are checked by running the app.

---

## 🙏 Credits

- **Nutrition data:** [USDA FoodData Central](https://fdc.nal.usda.gov/)
- **Food photos:** Wikimedia Commons and Openverse. Each photo's author and licence is listed in [`wwwroot/images/foods/CREDITS.txt`](wwwroot/images/foods/CREDITS.txt).
- **Page banner photos:** [Unsplash](https://unsplash.com/license). The sources are listed in [`wwwroot/images/banners/SOURCES.txt`](wwwroot/images/banners/SOURCES.txt).
- **Framework and styling:** [.NET](https://dotnet.microsoft.com), [Bootstrap](https://getbootstrap.com)
