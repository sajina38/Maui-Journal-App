using SQLite;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JournalApp_One.Models
{
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int UserId { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; }


        // Stores HASHED 4-digit PIN
        [Required]
        public string PinHash { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}