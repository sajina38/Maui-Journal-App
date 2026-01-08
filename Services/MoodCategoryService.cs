using JournalApp_One.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace JournalApp_One.Services
{
    public class MoodCategoryService : DatabaseService
    {
        private bool _initialized;

        public async Task InitializeAsync()
        {
            if (_initialized) return;

            await _db.CreateTableAsync<MoodCategory>();

            if (await _db.Table<MoodCategory>().CountAsync() == 0)
            {
                await _db.InsertAllAsync(new[]
                {
                    new MoodCategory { Name = "Positive", IsPredefined = true },
                    new MoodCategory { Name = "Neutral",  IsPredefined = true },
                    new MoodCategory { Name = "Negative", IsPredefined = true }
                });
            }

            _initialized = true;
        }

        public Task<List<MoodCategory>> GetCategoriesAsync() =>
            _db.Table<MoodCategory>().ToListAsync();

        public async Task<(bool Success, string ErrorMessage)> ValidateAndSaveCategoryAsync(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
            {
                return (false, "Category name cannot be empty.");
            }

            var trimmedName = categoryName.Trim();

            var existingCategory = await _db.Table<MoodCategory>()
                .Where(c => c.Name.ToLower() == trimmedName.ToLower())
                .FirstOrDefaultAsync();

            if (existingCategory != null)
            {
                return (false, "Category already exists.");
            }

            try
            {
                var newCategory = new MoodCategory
                {
                    Name = trimmedName,
                    IsPredefined = false
                };

                await _db.InsertAsync(newCategory);
                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, $"Error saving category: {ex.Message}");
            }
        }

        public Task<int> SaveCategoryAsync(MoodCategory category) =>
            category.MoodCategoryId != 0
                ? _db.UpdateAsync(category)
                : _db.InsertAsync(category);

        public async Task<int> DeleteCategoryAsync(MoodCategory category)
        {
            if (category.IsPredefined)
                throw new Exception("Predefined categories cannot be deleted.");

            return await _db.DeleteAsync(category);
        }
    }
}