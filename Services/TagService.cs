using JournalApp_One.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace JournalApp_One.Services
{
    public class TagService : DatabaseService
    {
        private bool _initialized;

        public async Task InitializeAsync()
        {
            if (_initialized) return;

            await _db.CreateTableAsync<Tag>();

            if (await _db.Table<Tag>().CountAsync() == 0)
            {
                await SeedTagsAsync();
            }

            _initialized = true;
        }

        private async Task SeedTagsAsync()
        {
            string[] tags =
            {
                "Work","Career","Studies","Family","Friends","Relationships",
                "Health","Fitness","Personal Growth","Self-care","Hobbies",
                "Travel","Nature","Finance","Spirituality",
                "Birthday","Holiday","Vacation","Celebration",
                "Exercise","Reading","Writing","Cooking",
                "Meditation","Yoga","Music","Shopping",
                "Parenting","Projects","Planning","Reflection"
            };

            foreach (var t in tags)
            {
                await _db.InsertAsync(new Tag
                {
                    TagName = t,
                    IsPredefined = true
                });
            }
        }

        public Task<List<Tag>> GetAllTagsAsync() =>
            _db.Table<Tag>().ToListAsync();

        public Task<int> SaveTagAsync(Tag tag) =>
            tag.TagId != 0
                ? _db.UpdateAsync(tag)
                : _db.InsertAsync(tag);

        public async Task<int> DeleteTagAsync(Tag tag)
        {
            if (tag.IsPredefined)
                throw new Exception("Predefined tags cannot be deleted.");

            return await _db.DeleteAsync(tag);
        }
    }
}