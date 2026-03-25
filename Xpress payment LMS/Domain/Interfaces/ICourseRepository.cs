using Xpress_payment_LMS.Domain.Entities;

namespace Xpress_payment_LMS.Domain.Interfaces
{
    public interface ICourseRepository
    {
        Task<int> CreateCourseAsync(Course course);
        Task<Course> GetCourseByIdAsync(int courseId);
        // Add other course related methods as needed (e.g., GetAllCourses, UpdateCourse, DeleteCourse)
    }
}
