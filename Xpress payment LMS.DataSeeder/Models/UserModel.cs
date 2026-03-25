using System;

namespace Xpress_payment_LMS.DataSeeder.Models
{
    public class UserModel
    {
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string RoleName { get; set; }
        public DateTime RegistrationDate { get; set; }
    }
}
