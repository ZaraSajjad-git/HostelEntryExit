using System.Linq;
using WindowsFormsApp1HostelEntryExitSystem.Data;
using WindowsFormsApp1HostelEntryExitSystem.Models;

namespace WindowsFormsApp1HostelEntryExitSystem.Services
{
    public class UserService
    {
        private HostelDbContext db = new HostelDbContext();


    // Register User
    public bool RegisterUser(string username, string password)
        {
            // Check if username already exists
            var existingUser = db.Users
                                 .FirstOrDefault(u => u.Username == username);

            if (existingUser != null)
            {
                return false;
            }

            // Create new user
            User user = new User()
            {
                Username = username,
                Password = password
            };

            // Save user in database
            db.Users.Add(user);
            db.SaveChanges();

            return true;
        }

        // Login User
        public bool LoginUser(string username, string password)
        {
            var user = db.Users.FirstOrDefault(u =>
                u.Username == username &&
                u.Password == password);

            return user != null;
        }
    }

}
