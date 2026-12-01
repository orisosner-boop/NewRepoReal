using System.Collections.Generic;

namespace WiseCart.ViewModels
{
    public class ShoppingListViewModel
    {
        public string Title { get; set; } = "רשימת הקניות שלי";

        public string Description { get; set; } = "רשימת הקניות המשפחתית";

        public List<ShoppingItem> Products { get; set; } = new List<ShoppingItem>
        {
            new ShoppingItem { Name = "חלב", Quantity = "2 בקבוקים" },
            new ShoppingItem { Name = "לחם", Quantity = "1 כיכר" },
            new ShoppingItem { Name = "ביצים", Quantity = "12 יחידות" },
            new ShoppingItem { Name = "עגבניות", Quantity = "1 קילו" },
            new ShoppingItem { Name = "פסטה", Quantity = "2 חבילות", IsPurchased = true }
        };
    }

    public class ShoppingItem
    {
        public string Name { get; set; } = "";

        public string Quantity { get; set; } = "";

        public bool IsPurchased { get; set; }
    }
}