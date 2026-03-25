using CsvHelper;
using CsvHelper.Configuration;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Globalization;
using Xpress_payment_LMS.DataSeeder.Models;
using Xpress_payment_LMS.Infrastructure.Data; // To access DapperContext

// --- Configuration Setup ---
var builder = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    // Add appsettings.json from the main project
    .AddJsonFile("../Xpress payment LMS/appsettings.json", optional: false, reloadOnChange: true);

IConfiguration config = builder.Build();

// --- Dapper Context Setup ---
var dapperContext = new DapperContext(config);

Console.WriteLine("Starting data seeding...");

// --- Seeding Logic ---
try
{
    using (var connection = dapperContext.CreateConnection())
    {
        connection.Open();

        // 1. Seed Roles
        Console.WriteLine("Seeding Roles...");
        var rolesPath = "../Xpress payment LMS/Data/roles.csv";
        using (var reader = new StreamReader(rolesPath))
        using (var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)))
        {
            var records = csv.GetRecords<RoleModel>().ToList();
            foreach (var record in records)
            {
                var parameters = new DynamicParameters();
                parameters.Add("@RoleName", record.RoleName);
                // Call sp_CreateRole or similar. For simplicity, just insert unique roles.
                // Assuming sp_CreateUser handles role creation if not exists.
                // For now, let's just make sure the roles are there for later inserts.
                // If the roles table is empty, we can insert them.
                var existingRole = connection.QueryFirstOrDefault<int?>(
                    "SELECT RoleID FROM Roles WHERE RoleName = @RoleName", new { RoleName = record.RoleName });

                if (!existingRole.HasValue)
                {
                    connection.Execute("INSERT INTO Roles (RoleName) VALUES (@RoleName)", new { RoleName = record.RoleName });
                }
            }
        }
        Console.WriteLine("Roles seeded.");

        // Dictionaries to store ID mappings
        var userIds = new Dictionary<string, int>(); // Username to UserID
        var categoryIds = new Dictionary<string, int>(); // CategoryName to CategoryID
        var courseIds = new Dictionary<string, int>(); // CourseTitle to CourseID

        // 2. Seed Users
        Console.WriteLine("Seeding Users...");
        var usersPath = "../Xpress payment LMS/Data/users.csv";
        using (var reader = new StreamReader(usersPath))
        using (var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)))
        {
            var records = csv.GetRecords<UserModel>().ToList();
            foreach (var record in records)
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Username", record.Username);
                parameters.Add("@PasswordHash", record.PasswordHash);
                parameters.Add("@Email", record.Email);
                parameters.Add("@FirstName", record.FirstName);
                parameters.Add("@LastName", record.LastName);
                parameters.Add("@RoleName", record.RoleName); // RoleName, not RoleID

                var newUserId = connection.QuerySingle<int>("sp_CreateUser", parameters, commandType: CommandType.StoredProcedure);
                userIds[record.Username] = newUserId;
            }
        }
        Console.WriteLine($"Users seeded. Total: {userIds.Count}");

        // 3. Seed Categories
        Console.WriteLine("Seeding Categories...");
        var categoriesPath = "../Xpress payment LMS/Data/categories.csv";
        using (var reader = new StreamReader(categoriesPath))
        using (var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)))
        {
            var records = csv.GetRecords<CategoryModel>().ToList();
            foreach (var record in records)
            {
                var parameters = new DynamicParameters();
                parameters.Add("@CategoryName", record.CategoryName);
                parameters.Add("@CategoryID", dbType: DbType.Int32, direction: ParameterDirection.Output);

                connection.Execute("sp_CreateCategoryIfNotExists", parameters, commandType: CommandType.StoredProcedure);
                categoryIds[record.CategoryName] = parameters.Get<int>("@CategoryID");
            }
        }
        Console.WriteLine($"Categories seeded. Total: {categoryIds.Count}");

        // 4. Seed Courses
        Console.WriteLine("Seeding Courses...");
        var coursesPath = "../Xpress payment LMS/Data/courses.csv";
        using (var reader = new StreamReader(coursesPath))
        using (var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)))
        {
            var records = csv.GetRecords<CourseModel>().ToList();
            foreach (var record in records)
            {
                if (!userIds.TryGetValue(record.InstructorUsername, out int instructorId))
                {
                    Console.WriteLine($"Warning: Instructor '{record.InstructorUsername}' not found for course '{record.CourseTitle}'. Skipping course.");
                    continue;
                }
                if (!categoryIds.TryGetValue(record.CategoryName, out int categoryId))
                {
                    Console.WriteLine($"Warning: Category '{record.CategoryName}' not found for course '{record.CourseTitle}'. Skipping course.");
                    continue;
                }

                var parameters = new DynamicParameters();
                parameters.Add("@CourseTitle", record.CourseTitle);
                parameters.Add("@Description", record.Description);
                parameters.Add("@InstructorID", instructorId);
                parameters.Add("@CategoryName", record.CategoryName); // Stored procedure will handle category ID lookup
                parameters.Add("@ThumbnailPath", record.ThumbnailPath);
                parameters.Add("@ResourceFilePath", record.ResourceFilePath);
                // CreationDate is handled by DB default GETDATE(), but we can pass it if needed
                // parameters.Add("@CreationDate", record.CreationDate);

                var newCourseId = connection.QuerySingle<int>("sp_CreateCourse", parameters, commandType: CommandType.StoredProcedure);
                courseIds[record.CourseTitle] = newCourseId;
            }
        }
        Console.WriteLine($"Courses seeded. Total: {courseIds.Count}");

        // 5. Seed Attempts
        Console.WriteLine("Seeding Attempts...");
        var attemptsPath = "../Xpress payment LMS/Data/attempts.csv";
        using (var reader = new StreamReader(attemptsPath))
        using (var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)))
        {
            var records = csv.GetRecords<AttemptModel>().ToList();
            foreach (var record in records)
            {
                if (!userIds.TryGetValue(record.Username, out int userId))
                {
                    Console.WriteLine($"Warning: User '{record.Username}' not found for attempt on course '{record.CourseTitle}'. Skipping attempt.");
                    continue;
                }
                if (!courseIds.TryGetValue(record.CourseTitle, out int courseId))
                {
                    Console.WriteLine($"Warning: Course '{record.CourseTitle}' not found for user '{record.Username}'. Skipping attempt.");
                    continue;
                }

                var parameters = new DynamicParameters();
                parameters.Add("@UserID", userId);
                parameters.Add("@CourseID", courseId);
                parameters.Add("@Score", record.Score);
                // AttemptDate is handled by DB default GETDATE(), but we can pass it if needed
                // parameters.Add("@AttemptDate", record.AttemptDate);

                connection.Execute("sp_CreateAttempt", parameters, commandType: CommandType.StoredProcedure);
            }
        }
        Console.WriteLine("Attempts seeded.");

        connection.Close();
    }
    Console.WriteLine("Data seeding completed successfully!");
}
catch (Exception ex)
{
    Console.WriteLine($"An error occurred during data seeding: {ex.Message}");
    Console.WriteLine(ex.StackTrace);
}