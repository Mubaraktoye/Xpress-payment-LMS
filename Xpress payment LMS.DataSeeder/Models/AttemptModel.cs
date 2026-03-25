using System;

namespace Xpress_payment_LMS.DataSeeder.Models
{
    public class AttemptModel
    {
        public string Username { get; set; } // Will map to UserID
        public string CourseTitle { get; set; } // Will map to CourseID
        public int Score { get; set; }
        public DateTime AttemptDate { get; set; }
    }
}
