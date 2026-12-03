using SQLite;

namespace WiseCart.Models
{
    [Table ("ShoppingItems")]

    public class ShoppingItem
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        
        [NotNull, Indexed]
        public int FamilyId { get; set; }

        [NotNull]
        public string Name { get; set; } = "";

        public int Quantity { get; set; } = 1;

        public string Category { get; set; } = "";

        public bool IsPurchased { get; set; } = false;

        public DateTime? PurchasedAt { get; set; }
    }
}