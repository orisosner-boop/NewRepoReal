using SQLite;

namespace WiseCart.Models
{
    [Table ("Families")]

    public class Family
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull]
        public string Name { get; set; } = "";

        [NotNull, Unique]
        public string InviteCode { get; set; } = "";
    }
}