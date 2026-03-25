using Dapper;
using System.Data;
using Xpress_payment_LMS.Domain.Entities;
using Xpress_payment_LMS.Domain.Interfaces;
using Xpress_payment_LMS.Infrastructure.Data;

namespace Xpress_payment_LMS.Infrastructure.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly DapperContext _context;

        public CourseRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<int> CreateCourseAsync(Course course)
        {
            var procedureName = "sp_CreateCourse";
            var parameters = new DynamicParameters();
            parameters.Add("@CourseTitle", course.CourseTitle, DbType.String, ParameterDirection.Input);
            parameters.Add("@Description", course.Description, DbType.String, ParameterDirection.Input);
            parameters.Add("@InstructorID", course.InstructorID, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@CategoryName", course.CategoryName, DbType.String, ParameterDirection.Input); // Pass CategoryName
            parameters.Add("@ThumbnailPath", course.ThumbnailPath, DbType.String, ParameterDirection.Input);
            parameters.Add("@ResourceFilePath", course.ResourceFilePath, DbType.String, ParameterDirection.Input);

            using (var connection = _context.CreateConnection())
            {
                var newCourseId = await connection.QuerySingleAsync<int>(procedureName, parameters, commandType: CommandType.StoredProcedure);
                return newCourseId;
            }
        }

        public async Task<Course> GetCourseByIdAsync(int courseId)
        {
            var procedureName = "sp_GetCourseByID";
            var parameters = new DynamicParameters();
            parameters.Add("@CourseID", courseId, DbType.Int32, ParameterDirection.Input);

            using (var connection = _context.CreateConnection())
            {
                var course = await connection.QueryFirstOrDefaultAsync<Course>(procedureName, parameters, commandType: CommandType.StoredProcedure);
                return course;
            }
        }
    }
}
