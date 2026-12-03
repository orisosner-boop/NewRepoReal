using SQLite;

namespace WiseCart.Models
{
    [Table("Users")]
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull]
        public string FullName { get; set; } = string.Empty;

        [Unique, NotNull]
        public string Email { get; set; } = string.Empty;

        [NotNull]
        public string PasswordHash { get; set; } = string.Empty;

        [NotNull]
        public string Role { get; set; } = "User";

        [Indexed]
        public int? FamilyId { get; set; }

    }
}