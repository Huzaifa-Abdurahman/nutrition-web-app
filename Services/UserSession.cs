
using NutritionCalculatorApp.Models;

namespace NutritionCalculatorApp.Services
{
    public class UserSession
    {
        public User? CurrentUser { get; private set; }

        // The navbar listens to this so it updates after login/logout
        public event Action? OnChange;

        public bool IsLoggedIn => CurrentUser != null;

        // Admin is a separate login (hardcoded on the /adminonly page)
        public bool IsAdmin { get; private set; }

        public void SetUser(User user)
        {
            CurrentUser = user;
            OnChange?.Invoke();
        }

        public void Logout()
        {
            CurrentUser = null;
            OnChange?.Invoke();
        }

        public void LoginAdmin()
        {
            IsAdmin = true;
        }

        public void LogoutAdmin()
        {
            IsAdmin = false;
        }
    }
}
