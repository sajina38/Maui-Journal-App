using JournalApp_One.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace JournalApp_One.Services
{
    public class UserService : DatabaseService
    {
        private bool _initialized;

        public async Task InitializeAsync()
        {
            if (_initialized) return;

            try
            {
                // Try to create the table - this will succeed if it doesn't exist
                await _db.CreateTableAsync<User>();
            }
            catch (Exception ex)
            {
                // If table creation fails due to schema mismatch, drop and recreate
                if (ex.Message.Contains("PRIMARY KEY"))
                {
                    await _db.DropTableAsync<User>();
                    await _db.CreateTableAsync<User>();
                }
                else
                {
                    throw;
                }
            }
            
            _initialized = true;
        }

        public Task<List<User>> GetUsersAsync() =>
            _db.Table<User>().ToListAsync();

        public Task<int> SaveUserAsync(User user) =>
            user.UserId != 0
                ? _db.UpdateAsync(user)
                : _db.InsertAsync(user);

        public Task<int> DeleteUserAsync(User user) =>
            _db.DeleteAsync(user);
    }
}