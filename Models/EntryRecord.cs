using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WindowsFormsApp1HostelEntryExitSystem.Models
{
    public class EntryRecord
    {
        [Key]
        public int EntryId { get; set; }

        [ForeignKey("Student")]
        public int StudentId { get; set; }

        public DateTime EntryDateTime { get; set; }

        // Navigation Property
        public virtual Student Student { get; set; }
    }
}