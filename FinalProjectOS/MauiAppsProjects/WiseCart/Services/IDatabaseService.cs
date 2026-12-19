using WiseCart.Models;

namespace WiseCart.Services
{
    public interface IDatabaseService
    {
        Task InitializeAsync();

        // User management
        Task<User?> GetUserAsync(string email);
        Task<bool> RegisterUserAsync(User user);
        Task<User?> ValidateUserAsync(string email, string password);
        Task<bool> DoesUserExistAsync(string email);

        // Families CRUD
        Task<List<Family>> GetFamiliesAsync();
        Task<int> SaveFamilyAsync(Family family);
        Task<int> DeleteFamilyAsync(Family family);

        // ShoppingItems CRUD
        Task<List<ShoppingItem>> GetShoppingItemsByFamilyAsync(int familyId);
        Task<int> SaveShoppingItemAsync(ShoppingItem item);
        Task<int> DeleteShoppingItemAsync(ShoppingItem item);
    }
}