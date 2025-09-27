using SQLite;
using SQLiteApp.Models;
using SQLiteApp.Services;

namespace SQLiteApp.Data
{
    public class UserRepository : IUserRepository
    {
        private SQLiteAsyncConnection _database;

        public UserRepository()
        {

        }

        private async Task GetDatabaseAsync()
        {
            if (_database == null)
            {
                _database = await SQLiteDatabaseHelper.GetConnectionAsync();
            }
        }


        public async Task<User> CreateUserAsync(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "User cannot be null");
            }

            await GetDatabaseAsync();

            await _database.InsertAsync(user);

            return user;
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            await GetDatabaseAsync();

            return await _database.Table<User>().Where(x => x.Email == email).FirstOrDefaultAsync();
        }

        public async Task<User> GetUserByIdAsync(string id)
        {
            await GetDatabaseAsync();

            return await _database.Table<User>().Where(x => x.UserId == id).FirstOrDefaultAsync();
        }
    }
}
