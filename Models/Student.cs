using System.ComponentModel.DataAnnotations;

namespace WindowsFormsApp1HostelEntryExitSystem.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required]
        public string RegistrationNo { get; set; }

        [Required]
        public string StudentName { get; set; }

        [Required]
        public string Department { get; set; }

        [Required]
        public string RoomNo { get; set; }

        [Required]
        public string PhoneNo { get; set; }

        public string Status { get; set; } = "Inside";
    }
}