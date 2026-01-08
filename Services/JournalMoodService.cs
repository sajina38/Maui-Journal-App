using JournalApp_One.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace JournalApp_One.Services
{
    public class JournalMoodService : DatabaseService
    {
        private bool _initialized;

        public async Task InitializeAsync()
        {
            if (_initialized) return;

            await _db.CreateTableAsync<JournalMood>();
            _initialized = true;
        }

        public Task<List<JournalMood>> GetSecondaryMoodsAsync(int journalId) =>
            _db.Table<JournalMood>()
                .Where(jm => jm.JournalId == journalId)
                .ToListAsync();

        public async Task<int> AddSecondaryMoodAsync(JournalMood mood)
        {
            var count = await _db.Table<JournalMood>()
                .Where(jm => jm.JournalId == mood.JournalId)
                .CountAsync();

            if (count >= 2)
                throw new Exception("Only two secondary moods allowed.");

            return await _db.InsertAsync(mood);
        }

        public Task<int> DeleteSecondaryMoodAsync(JournalMood mood) =>
            _db.DeleteAsync(mood);
    }
}