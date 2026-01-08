
using JournalApp_One.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace JournalApp_One.Services
{
    public class JournalService : DatabaseService
    {
        private bool _initialized;

        public async Task InitializeAsync()
        {
            if (_initialized) return;

            await _db.CreateTableAsync<Journal>();
            _initialized = true;
        }

        public Task<List<Journal>> GetJournalsAsync(int userId) =>
            _db.Table<Journal>()
                .Where(j => j.UserId == userId)
                .OrderByDescending(j => j.EntryDate)
                .ToListAsync();

        public Task<Journal> GetJournalByDateAsync(int userId, DateTime date) =>
            _db.Table<Journal>()
                .Where(j => j.UserId == userId && j.EntryDate == date)
                .FirstOrDefaultAsync();

        public Task<int> SaveJournalAsync(Journal journal) =>
            journal.JournalId != 0
                ? _db.UpdateAsync(journal)
                : _db.InsertAsync(journal);

        public Task<int> DeleteJournalAsync(Journal journal) =>
            _db.DeleteAsync(journal);
    }
}