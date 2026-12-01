using System.Collections.Generic;

namespace WiseCart.ViewModels
{
    public class HistoryViewModel
    {
        public string Title { get; set; } = "היסטוריית הקניות שלי";

        public string Description { get; set; } = "צפייה בקניות קודמות של המשפחה";

        public List<Purchase> Purchases { get; set; } = new List<Purchase>
        {
            new Purchase
            {
                Date = "01/12/2026",
                ProductCount = 8,
                PurchasedBy = "אמא"
            },
            new Purchase
            {
                Date = "28/11/2026",
                ProductCount = 12,
                PurchasedBy = "אבא"
            },
            new Purchase
            {
                Date = "25/11/2026",
                ProductCount = 5,
                PurchasedBy = "אני"
            }
        };
    }

    public class Purchase
    {
        public string Date { get; set; } = "";

        public int ProductCount { get; set; }

        public string PurchasedBy { get; set; } = "";
    }
}