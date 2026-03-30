using System.Collections.Generic;
using System.Linq;
using DG_ASSIGNMENT_1.Models;

namespace DG_ASSIGNMENT_1.Repositories
{
    public static class UserRepository
    {
        private static List<User> users = new List<User>();

        public static bool EmailExists(string email)
        {
            return users.Any(u => u.Email == email);
        }

        public static void AddUser(User user)
        {
            users.Add(user);
        }

        public static User ValidateLogin(string email, string password)
        {
            return users.FirstOrDefault(u => u.Email == email && u.Password == password);
        }

        public static User GetByEmail(string email)
        {
            return users.FirstOrDefault(u => u.Email == email);
        }
    }
}
