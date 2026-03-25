# XPRESS-LEARN Learning Management System (LMS) Prototype

## Project Description
This project is a functional prototype of a Learning Management System (LMS) named XPRESS-LEARN, built using ASP.NET Core and SQL Server. It demonstrates key functionalities such as database schema design, data seeding, course management for administrators, and an analytics dashboard with a leaderboard.

## Features Implemented
1.  **Database Schema Design**: A relational database schema for `Users`, `Roles`, `Categories`, `Courses`, and `Attempts` inspired by modern LMS platforms.
2.  **Data Seeding**: A mechanism to populate the database with realistic sample data for testing and demonstration purposes.
3.  **Course Management**: An ASP.NET Core module allowing administrators to create new courses, including:
    *   Form-like API endpoint to capture course details.
    *   File upload functionality for course thumbnails and resource files.
4.  **Analytics Dashboard**: A specialized reporting page featuring a Leaderboard, displaying users with the highest scores within each distinct course category. This is presented via a dynamic UI using JavaScript/Ajax.

## Technologies Used
*   **Backend**: ASP.NET Core 8.0 (C#)
*   **Database**: Microsoft SQL Server
*   **ORM**: Dapper
*   **Frontend (Leaderboard UI)**: HTML, CSS, JavaScript (Ajax)
*   **Data Seeding**: CsvHelper, Microsoft.Extensions.Configuration
*   **API Documentation**: Swashbuckle.AspNetCore (Swagger/OpenAPI)

## Database Setup Instructions

1.  **SQL Server Instance**: Ensure you have a running instance of Microsoft SQL Server (including SQL Server Express LocalDB, which is typically installed with Visual Studio).
2.  **Connection String**: The application expects a connection string named "DefaultConnection" in `Xpress payment LMS/appsettings.json`. By default, it's configured for LocalDB:
    ```json
    "ConnectionStrings": {
      "DefaultConnection": "Server=(localdb)\mssqllocaldb;Database=XpressLearnDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False"
    }
    ```
    You can modify `XpressLearnDB` to your desired database name.
3.  **Create Database and Tables**:
    *   Open `Xpress payment LMS/SqlScripts/CreateTables.sql`.
    *   Execute this script against your SQL Server instance (e.g., using SQL Server Management Studio or Azure Data Studio) to create the `XpressLearnDB` database and all necessary tables (`Roles`, `Users`, `Categories`, `Courses`, `Attempts`).
4.  **Create Stored Procedures**:
    *   Open `Xpress payment LMS/SqlScripts/StoredProcedures.sql`.
    *   Execute this script against your `XpressLearnDB` database to create the stored procedures used by the application (e.g., `sp_CreateUser`, `sp_CreateCourse`, `sp_GetLeaderboard`).

## Application Setup and Run Instructions

1.  **Clone the Repository**: (Once hosted on GitHub)
    ```bash
    git clone <repository_url>
    cd Xpress-payment-LMS
    ```
2.  **Open in Visual Studio**: Open the `Xpress payment LMS.sln` solution file.
3.  **Restore NuGet Packages**: Visual Studio should automatically restore NuGet packages. If not, run:
    ```bash
    dotnet restore
    ```
4.  **Build the Solution**: Build the solution to ensure all projects compile successfully.
    ```bash
    dotnet build
    ```
5.  **Run the Main Application**:
    *   Set `Xpress payment LMS` as the startup project.
    *   Run the application (F5 or Ctrl+F5). This will launch the ASP.NET Core API.
    *   The Swagger UI will typically open in your browser (e.g., `https://localhost:XXXX/swagger`).

## Data Seeding Instructions

After setting up the database and running the main application (to ensure the database exists and is accessible), you can seed initial data:

1.  **Navigate to DataSeeder Project**:
    ```bash
    cd "Xpress payment LMS/Xpress payment LMS.DataSeeder"
    ```
2.  **Run the Data Seeder**:
    ```bash
    dotnet run
    ```
    This will execute the `Xpress_payment_LMS.DataSeeder` console application, which reads from the CSV files located in `Xpress payment LMS/Data` and populates your `XpressLearnDB` database using the defined stored procedures. You will see console output indicating the seeding progress. Note: make sure you get the relative path right or better still, use absolute path for the appsettings.json

    *Note: The CSV files in `Xpress payment LMS/Data` are placeholders for the actual Mockaroo generated data. For a larger dataset, you would replace these files with your Mockaroo outputs.*

## API Endpoints

Once the `Xpress payment LMS` application is running, you can interact with the following API endpoints (accessible via Swagger UI):

*   **Course Management**:
    *   `POST /api/Courses/create`: Create a new course.
        *   **Body (Form Data)**: `CourseTitle`, `Description`, `InstructorUsername`, `CategoryName`, `thumbnailFile` (IFormFile), `resourceFile` (IFormFile).
*   **Analytics Dashboard**:
    *   `GET /api/Analytics/leaderboard`: Retrieve the leaderboard data.

## Leaderboard UI Access

After the main application is running and data has been seeded, you can view the dynamic leaderboard UI by navigating to:

`https://localhost:XXXX/leaderboard.html` (replace `XXXX` with your application's port, typically shown in the console output or browser address bar from Swagger).

## Future Enhancements
this is basic implementation of the task due to timeframe. but ofcourse enhancements can be achived.
*   User authentication and authorization (e.g., JWT).
*   Frontend development for all features (e.g., React, Angular, Blazor).
*   Additional CRUD operations for Courses, Users, Categories, and Attempts.
*   More robust error handling and logging.
*   Comprehensive unit and integration testing.
*   Detailed course content management (lessons, quizzes).
*   Search and filtering capabilities for courses.
*   User profiles and enrollment.
