using Microsoft.AspNetCore.Mvc;
using Xpress_payment_LMS.Domain.Entities;
using Xpress_payment_LMS.Domain.Interfaces;
using Xpress_payment_LMS.Models; // For CourseCreateModel
using System.IO;
using Microsoft.AspNetCore.Hosting; // For IWebHostEnvironment

namespace Xpress_payment_LMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseRepository _courseRepository;
        private readonly IUserRepository _userRepository;
        private readonly IWebHostEnvironment _env; // To access wwwroot for file uploads

        public CoursesController(ICourseRepository courseRepository, IUserRepository userRepository, IWebHostEnvironment env)
        {
            _courseRepository = courseRepository;
            _userRepository = userRepository;
            _env = env;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateCourse([FromForm] CourseCreateModel model, IFormFile thumbnailFile, IFormFile resourceFile)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // 1. Get InstructorID
            var instructor = await _userRepository.GetUserByUsernameAsync(model.InstructorUsername);
            if (instructor == null)
            {
                return BadRequest($"Instructor with username '{model.InstructorUsername}' not found.");
            }
            if (instructor.RoleName != "Instructor" && instructor.RoleName != "Admin")
            {
                return Unauthorized("Only Instructors or Admins can create courses.");
            }

            // 2. Handle File Uploads
            string thumbnailPath = null;
            string resourceFilePath = null;

            if (thumbnailFile != null && thumbnailFile.Length > 0)
            {
                thumbnailPath = await SaveFile(thumbnailFile, "thumbnails");
            }

            if (resourceFile != null && resourceFile.Length > 0)
            {
                resourceFilePath = await SaveFile(resourceFile, "resources");
            }

            // 3. Create Course Entity
            var course = new Course
            {
                CourseTitle = model.CourseTitle,
                Description = model.Description,
                InstructorID = instructor.UserID,
                CategoryName = model.CategoryName, // Passed to SP, which handles CategoryID lookup/creation
                ThumbnailPath = thumbnailPath,
                ResourceFilePath = resourceFilePath
            };

            // 4. Save Course to Database
            var newCourseId = await _courseRepository.CreateCourseAsync(course);

            return CreatedAtAction(nameof(GetCourseById), new { courseId = newCourseId }, new { CourseId = newCourseId, Message = "Course created successfully." });
        }

        [HttpGet("{courseId}")]
        public async Task<IActionResult> GetCourseById(int courseId)
        {
            var course = await _courseRepository.GetCourseByIdAsync(courseId);
            if (course == null)
            {
                return NotFound($"Course with ID {courseId} not found.");
            }
            return Ok(course);
        }

        private async Task<string> SaveFile(IFormFile file, string folderName)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", folderName);
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return $"/uploads/{folderName}/{uniqueFileName}"; // Return relative path for database
        }
    }
}
