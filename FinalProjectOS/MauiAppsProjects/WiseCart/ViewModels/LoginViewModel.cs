using System.Windows.Input;
using WiseCart.Models;
using WiseCart.Services;

namespace WiseCart.ViewModels
{
    public class LoginViewModel
    {
        private readonly IDatabaseService _dbService;

        public string Title { get; set; } = "WiseCart";

        public string WelcomeMessage { get; set; } = "ברוכים הבאים!";

        public string Email { get; set; } = "";

        public string Password { get; set; } = "";

        public ICommand LoginCommand { get; }

        public ICommand RegisterCommand { get; }

        public LoginViewModel(IDatabaseService dbService)
        {
            _dbService = dbService;

            LoginCommand = new Command(async () =>
                await LoginAsync());

            RegisterCommand = new Command(async () =>
                await Shell.Current.GoToAsync("//RegisterPage"));
        }

        private async Task LoginAsync()
        {
            if (string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(Password))
            {
                await Shell.Current.DisplayAlertAsync(
                    "שגיאה",
                    "יש למלא את כל השדות",
                    "אישור");

                return;
            }

            User? user = await _dbService.ValidateUserAsync(
                Email, Password);

            if (user != null)
            {
                AppSession.CurrentUser = user;

                await Shell.Current.GoToAsync("//ShoppingListPage");
            }
            else
            {
                await Shell.Current.DisplayAlertAsync(
                    "שגיאה",
                    "כתובת הדואר האלקטרוני או הסיסמה שגויות",
                    "אישור");
            }
        }
    }
}