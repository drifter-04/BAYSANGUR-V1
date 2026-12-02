using System;

namespace BAYSANGUR.Models
{
    public class Note
    {
        public int NoteID { get; set; }
        public string Title { get; set; }
        public string Content { get; set; } // Nullable in DB, string handles nulls naturally
        public DateTime CreatedDate { get; set; }
    }
}