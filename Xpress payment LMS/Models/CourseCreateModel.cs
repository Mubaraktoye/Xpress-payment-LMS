using System.ComponentModel.DataAnnotations;

namespace Xpress_payment_LMS.Models
{
    public class CourseCreateModel
    {
        [Required(ErrorMessage = "Course Title is required.")]
        [StringLength(255, ErrorMessage = "Course Title cannot exceed 255 characters.")]
        public string CourseTitle { get; set; }

        [StringLength(int.MaxValue, MinimumLength = 10, ErrorMessage = "Description must be at least 10 characters long.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Instructor Username is required.")]
        public string InstructorUsername { get; set; } // Will be mapped to InstructorID in the controller

        [Required(ErrorMessage = "Category Name is required.")]
        public string CategoryName { get; set; }

        // For file uploads, we'll use IFormFile in the controller action,
        // and these paths will be stored after successful upload.
        public string ThumbnailPath { get; set; }
        public string ResourceFilePath { get; set; }
    }
}
