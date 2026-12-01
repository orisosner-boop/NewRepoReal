using System.Collections.Generic;

namespace WiseCart.ViewModels
{
    public class AddProductViewModel
    {
        public string Title { get; set; } = "הוספת מצרך חדש";

        public string Description { get; set; } = "הוספת מצרך לרשימת הקניות";

        public string ProductName { get; set; } = "";

        public string Quantity { get; set; } = "";

        public string Notes { get; set; } = "";

        public string? SelectedCategory { get; set; }

        public List<string> Categories { get; set; } = new List<string>
        {
            "פירות וירקות",
            "מוצרי חלב",
            "בשר ודגים",
            "לחמים ומאפים",
            "משקאות",
            "אחר"
        };
    }
}