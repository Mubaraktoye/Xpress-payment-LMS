using System;

namespace Xpress_payment_LMS.DataSeeder.Models
{
    public class CourseModel
    {
        public string CourseTitle { get; set; }
        public string Description { get; set; }
        public string InstructorUsername { get; set; } // Will map to InstructorID
        public string CategoryName { get; set; }
        public string ThumbnailPath { get; set; }
        public string ResourceFilePath { get; set; }
        public DateTime CreationDate { get; set; }
    }
}
