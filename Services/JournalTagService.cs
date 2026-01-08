using JournalApp_One.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace JournalApp_One.Services
{
    public class JournalTagService : DatabaseService
    {
        private bool _initialized;

        public async Task InitializeAsync()
        {
            if (_initialized) return;

            await _db.CreateTableAsync<JournalTag>();
            _initialized = true;
        }

        public Task<List<JournalTag>> GetJournalTagsAsync(int journalId) =>
            _db.Table<JournalTag>()
                .Where(jt => jt.JournalId == journalId)
                .ToListAsync();

        public Task<int> AddTagAsync(JournalTag tag) =>
            _db.InsertAsync(tag);

        public Task<int> RemoveTagAsync(JournalTag tag) =>
            _db.DeleteAsync(tag);
    }
}