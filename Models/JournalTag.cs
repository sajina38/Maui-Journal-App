using SQLite;
using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace JournalApp_One.Models
{
    public class JournalTag
    {
        [PrimaryKey, AutoIncrement]
        public int JournalTagId { get; set; }

        [Required]
        public int JournalId { get; set; }

        [Required]
        public int TagId { get; set; }
    }
}