using MyMauiApp.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelloMauiApp.Services
{
    public class DatabaseService
    {

        private readonly SQLiteAsyncConnection _db;

        public DatabaseService(string dbPath)
        {
            _db = new SQLiteAsyncConnection(dbPath);
            _ = InitAsync();
        }

        private async Task InitAsync()
        {
            await _db.CreateTableAsync<User>();
        }
        // Save username (replace any existing one)
        public async Task SaveUsernameAsync(string username)
        {
            await _db.DeleteAllAsync<User>();
            await _db.InsertAsync(new User { Username = username });
        }

        // Get saved username
        public async Task<string?> GetUsernameAsync()
        {
            var user = await _db.Table<User>().FirstOrDefaultAsync();
            return user?.Username;
        }
    }
}
