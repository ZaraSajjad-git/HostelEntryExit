using System.Data.Entity;
using WindowsFormsApp1HostelEntryExitSystem.Models;

namespace WindowsFormsApp1HostelEntryExitSystem.Data
{
    public class HostelDbContext : DbContext
    {
        public HostelDbContext() : base("name=DbContext")
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<EntryRecord> EntryRecords { get; set; }
        public DbSet<ExitRecord> ExitRecords { get; set; }
    }
}