using System;

namespace Xpress_payment_LMS.Domain.Entities
{
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int RoleID { get; set; }
        public string RoleName { get; set; } // Joined from Roles table
        public DateTime RegistrationDate { get; set; }
    }
}
