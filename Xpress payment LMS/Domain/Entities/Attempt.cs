using System;

namespace Xpress_payment_LMS.Domain.Entities
{
    public class Attempt
    {
        public int AttemptID { get; set; }
        public int UserID { get; set; }
        public int CourseID { get; set; }
        public int Score { get; set; }
        public DateTime AttemptDate { get; set; }
    }
}
