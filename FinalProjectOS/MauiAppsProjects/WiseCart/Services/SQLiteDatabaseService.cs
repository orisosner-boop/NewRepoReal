using SQLite;
using WiseCart.Models;

namespace WiseCart.Services
{
    public class SQLiteDatabaseService : IDatabaseService
    {
        private SQLiteAsyncConnection? _connection;

        private readonly string _databasePath = Constants.DatabasePath;
        private readonly SQLiteOpenFlags _flags = Constants.Flags;

        public async Task InitializeAsync()
        {
            if (_connection != null)
                return;

            _connection = new SQLiteAsyncConnection(
                _databasePath, _flags);

            await _connection.CreateTableAsync<Family>();
            await _connection.CreateTableAsync<ShoppingItem>();
            await _connection.CreateTableAsync<User>();

            await SeedInitialDataAsync();
        }

        private async Task SeedInitialDataAsync()
        {
            if (await _connection!.Table<User>().CountAsync() == 0)
            {
                await _connection.InsertAsync(new User
                {
                    FullName = "Admin",
                    Email = "admin@wisecart.com",
                    PasswordHash = "Admin123",
                    Role = "Admin"
                });
            }

            if (await _connection.Table<Family>().CountAsync() == 0)
            {
                Family family = new Family
                {
                    Name = "Demo Family",
                    InviteCode = "DEMO123"
                };

                await _connection.InsertAsync(family);

                await _connection.InsertAsync(new ShoppingItem
                {
                    FamilyId = family.Id,
                    Name = "Milk",
                    Quantity = 2,
                    Category = "Dairy"
                });

                await _connection.InsertAsync(new ShoppingItem
                {
                    FamilyId = family.Id,
                    Name = "Bread",
                    Quantity = 1,
                    Category = "Bakery"
                });
            }
        }

        // User management

        public async Task<User?> GetUserAsync(string email)
        {
            await InitializeAsync();

            return await _connection!.Table<User>()
                .Where(u => u.Email.ToLower() == email.ToLower())
                .FirstOrDefaultAsync();
        }

        public async Task<bool> DoesUserExistAsync(string email)
        {
            return await GetUserAsync(email) != null;
        }

        public async Task<bool> RegisterUserAsync(User user)
        {
            await InitializeAsync();

            bool exists = await DoesUserExistAsync(user.Email);

            if (exists)
                return false;

            user.Role = "User";

            int result = await _connection!.InsertAsync(user);

            return result > 0;
        }

        public async Task<User?> ValidateUserAsync(
            string email, string password)
        {
            await InitializeAsync();

            return await _connection!.Table<User>()
                .Where(u => u.Email.ToLower() == email.ToLower()
                    && u.PasswordHash == password)
                .FirstOrDefaultAsync();
        }

        // Families CRUD

        public async Task<List<Family>> GetFamiliesAsync()
        {
            await InitializeAsync();

            return await _connection!.Table<Family>()
                .ToListAsync();
        }

        public async Task<int> SaveFamilyAsync(Family family)
        {
            await InitializeAsync();

            if (family.Id != 0)
                return await _connection!.UpdateAsync(family);

            return await _connection!.InsertAsync(family);
        }

        public async Task<int> DeleteFamilyAsync(Family family)
        {
            await InitializeAsync();

            await _connection!.Table<ShoppingItem>()
                .Where(i => i.FamilyId == family.Id)
                .DeleteAsync();

            await _connection.ExecuteAsync(
                "UPDATE Users SET FamilyId = NULL WHERE FamilyId = ?",
                family.Id);

            return await _connection.DeleteAsync(family);
        }

        // ShoppingItems CRUD

        public async Task<List<ShoppingItem>>
            GetShoppingItemsByFamilyAsync(int familyId)
        {
            await InitializeAsync();

            return await _connection!.Table<ShoppingItem>()
                .Where(i => i.FamilyId == familyId)
                .ToListAsync();
        }

        public async Task<int> SaveShoppingItemAsync(
            ShoppingItem item)
        {
            await InitializeAsync();

            if (item.Id != 0)
                return await _connection!.UpdateAsync(item);

            return await _connection!.InsertAsync(item);
        }

        public async Task<int> DeleteShoppingItemAsync(
            ShoppingItem item)
        {
            await InitializeAsync();

            return await _connection!.DeleteAsync(item);
        }
    }
}