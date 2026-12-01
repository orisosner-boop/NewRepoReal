namespace WiseCart.ViewModels
{
    public class RegisterViewModel
    {
        public string Title { get; set; } = "WiseCart";

        public string WelcomeMessage { get; set; } = "יצירת חשבון חדש";

        public string FullName { get; set; } = "";

        public string Email { get; set; } = "";

        public string Password { get; set; } = "";

        public string ConfirmPassword { get; set; } = "";
    }
}