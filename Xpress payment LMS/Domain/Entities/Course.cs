using System;

namespace Xpress_payment_LMS.Domain.Entities
{
    public class Course
    {
        public int CourseID { get; set; }
        public string CourseTitle { get; set; }
        public string Description { get; set; }
        public int InstructorID { get; set; }
        public string InstructorFirstName { get; set; } // Joined from Users table
        public string InstructorLastName { get; set; }  // Joined from Users table
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }    // Joined from Categories table
        public string ThumbnailPath { get; set; }
        public string ResourceFilePath { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime LastUpdatedDate { get; set; }
    }
}
