using System.Windows.Input;
using WiseCart.Models;
using WiseCart.Services;

namespace WiseCart.ViewModels
{
    public class RegisterViewModel
    {
        private readonly IDatabaseService _dbService;

        public string Title { get; set; } = "WiseCart";

        public string WelcomeMessage { get; set; } = "יצירת חשבון חדש";

        public string FullName { get; set; } = "";

        public string Email { get; set; } = "";

        public string Password { get; set; } = "";

        public string ConfirmPassword { get; set; } = "";

        public ICommand RegisterCommand { get; }

        public RegisterViewModel(IDatabaseService dbService)
        {
            _dbService = dbService;

            RegisterCommand = new Command(async () =>
                await RegisterAsync());
        }

        private async Task RegisterAsync()
        {
            if (string.IsNullOrWhiteSpace(FullName) ||
                string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(Password) ||
                string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                await Shell.Current.DisplayAlertAsync(
                    "שגיאה",
                    "יש למלא את כל השדות",
                    "אישור");

                return;
            }

            if (Password != ConfirmPassword)
            {
                await Shell.Current.DisplayAlertAsync(
                    "שגיאה",
                    "הסיסמאות אינן תואמות",
                    "אישור");

                return;
            }

            if (await _dbService.DoesUserExistAsync(Email))
            {
                await Shell.Current.DisplayAlertAsync(
                    "שגיאה",
                    "המשתמש כבר קיים במערכת",
                    "אישור");

                return;
            }

            User user = new User
            {
                FullName = FullName,
                Email = Email,
                PasswordHash = Password,
                Role = "User"
            };

            bool success = await _dbService.RegisterUserAsync(user);

            if (success)
            {
                await Shell.Current.DisplayAlertAsync(
                    "הצלחה",
                    "ההרשמה בוצעה בהצלחה",
                    "אישור");
            }
            else
            {
                await Shell.Current.DisplayAlertAsync(
                    "שגיאה",
                    "ההרשמה נכשלה",
                    "אישור");
            }
        }
    }
}