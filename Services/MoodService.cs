using JournalApp_One.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace JournalApp_One.Services
{
    public class MoodService : DatabaseService
    {
        private bool _initialized;

        public async Task InitializeAsync()
        {
            if (_initialized) return;

            await _db.CreateTableAsync<Mood>();

            if (await _db.Table<Mood>().CountAsync() == 0)
            {
                await SeedMoodsAsync();
            }

            _initialized = true;
        }

        private async Task SeedMoodsAsync()
        {
            var categories = await _db.Table<MoodCategory>().ToListAsync();

            int pos = categories.First(c => c.Name == "Positive").MoodCategoryId;
            int neu = categories.First(c => c.Name == "Neutral").MoodCategoryId;
            int neg = categories.First(c => c.Name == "Negative").MoodCategoryId;

            await _db.InsertAllAsync(new[]
            {
                new Mood { MoodName = "Happy", IsPredefined = true, MoodCategoryId = pos },
                new Mood { MoodName = "Excited", IsPredefined = true, MoodCategoryId = pos },
                new Mood { MoodName = "Relaxed", IsPredefined = true, MoodCategoryId = pos },
                new Mood { MoodName = "Grateful", IsPredefined = true, MoodCategoryId = pos },
                new Mood { MoodName = "Confident", IsPredefined = true, MoodCategoryId = pos },

                new Mood { MoodName = "Calm", IsPredefined = true, MoodCategoryId = neu },
                new Mood { MoodName = "Thoughtful", IsPredefined = true, MoodCategoryId = neu },
                new Mood { MoodName = "Curious", IsPredefined = true, MoodCategoryId = neu },
                new Mood { MoodName = "Nostalgic", IsPredefined = true, MoodCategoryId = neu },
                new Mood { MoodName = "Bored", IsPredefined = true, MoodCategoryId = neu },

                new Mood { MoodName = "Sad", IsPredefined = true, MoodCategoryId = neg },
                new Mood { MoodName = "Angry", IsPredefined = true, MoodCategoryId = neg },
                new Mood { MoodName = "Stressed", IsPredefined = true, MoodCategoryId = neg },
                new Mood { MoodName = "Lonely", IsPredefined = true, MoodCategoryId = neg },
                new Mood { MoodName = "Anxious", IsPredefined = true, MoodCategoryId = neg }
            });
        }

        public Task<List<Mood>> GetMoodsByCategoryAsync(int categoryId) =>
            _db.Table<Mood>()
               .Where(m => m.MoodCategoryId == categoryId)
               .ToListAsync();

        public Task<int> SaveMoodAsync(Mood mood) =>
            mood.MoodId != 0
                ? _db.UpdateAsync(mood)
                : _db.InsertAsync(mood);

        public async Task<int> DeleteMoodAsync(Mood mood)
        {
            if (mood.IsPredefined)
                throw new Exception("Predefined moods cannot be deleted.");

            return await _db.DeleteAsync(mood);
        }
    }
}