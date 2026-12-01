namespace WiseCart.ViewModels
{
    public class LoginViewModel
    {
        public string Title { get; set; } = "WiseCart";

        public string WelcomeMessage { get; set; } = "ברוכים הבאים!";

        public string Email { get; set; } = "";

        public string Password { get; set; } = "";
    }
}