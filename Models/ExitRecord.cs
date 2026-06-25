using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WindowsFormsApp1HostelEntryExitSystem.Models
{
    public class ExitRecord
    {
        [Key]
        public int ExitId { get; set; }

        [ForeignKey("Student")]
        public int StudentId { get; set; }

        [Required]
        public DateTime ExitDateTime { get; set; }

        [Required]
        public string Reason { get; set; }

        public DateTime ExpectedReturn { get; set; }

        // Navigation Property
        public virtual Student Student { get; set; }
    }
}