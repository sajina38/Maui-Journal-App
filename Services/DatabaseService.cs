using JournalApp_One.Models;
using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace JournalApp_One.Services
{
    public abstract class DatabaseService
    {
        protected readonly SQLiteAsyncConnection _db;


        protected DatabaseService()
        {
            var dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "journal_mgmt.db3");
            Console.WriteLine(dbPath);


            _db = new SQLiteAsyncConnection(dbPath);
        }

    }

}