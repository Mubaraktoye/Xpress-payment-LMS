-- Stored Procedure to Create a New User
CREATE PROCEDURE sp_CreateUser
    @Username NVARCHAR(100),
    @PasswordHash NVARCHAR(255),
    @Email NVARCHAR(100),
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @RoleName NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @RoleID INT;

    -- Get RoleID from RoleName
    SELECT @RoleID = RoleID FROM Roles WHERE RoleName = @RoleName;

    -- If RoleName does not exist, insert it (or handle as an error if roles are fixed)
    IF @RoleID IS NULL
    BEGIN
        INSERT INTO Roles (RoleName) VALUES (@RoleName);
        SET @RoleID = SCOPE_IDENTITY();
    END

    INSERT INTO Users (Username, PasswordHash, Email, FirstName, LastName, RoleID)
    VALUES (@Username, @PasswordHash, @Email, @FirstName, @LastName, @RoleID);

    SELECT SCOPE_IDENTITY() AS NewUserID; -- Return the ID of the newly created user
END;
GO

-- Stored Procedure to Get User by ID
CREATE PROCEDURE sp_GetUserByID
    @UserID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        u.UserID,
        u.Username,
        u.Email,
        u.FirstName,
        u.LastName,
        u.RegistrationDate,
        r.RoleName
    FROM Users u
    INNER JOIN Roles r ON u.RoleID = r.RoleID
    WHERE u.UserID = @UserID;
END;
GO

-- Stored Procedure to Get User by Username
CREATE PROCEDURE sp_GetUserByUsername
    @Username NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        u.UserID,
        u.Username,
        u.PasswordHash, -- Include PasswordHash for login validation
        u.Email,
        u.FirstName,
        u.LastName,
        u.RegistrationDate,
        r.RoleName
    FROM Users u
    INNER JOIN Roles r ON u.RoleID = r.RoleID
    WHERE u.Username = @Username;
END;
GO

-- Stored Procedure to Create a New Category (if not exists)
CREATE PROCEDURE sp_CreateCategoryIfNotExists
    @CategoryName NVARCHAR(100),
    @CategoryID INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT @CategoryID = CategoryID FROM Categories WHERE CategoryName = @CategoryName;

    IF @CategoryID IS NULL
    BEGIN
        INSERT INTO Categories (CategoryName) VALUES (@CategoryName);
        SET @CategoryID = SCOPE_IDENTITY();
    END
END;
GO

-- Stored Procedure to Create a New Course
CREATE PROCEDURE sp_CreateCourse
    @CourseTitle NVARCHAR(255),
    @Description NVARCHAR(MAX),
    @InstructorID INT,
    @CategoryName NVARCHAR(100),
    @ThumbnailPath NVARCHAR(255) = NULL,
    @ResourceFilePath NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CategoryID INT;

    -- Get or Create Category
    EXEC sp_CreateCategoryIfNotExists @CategoryName = @CategoryName, @CategoryID = @CategoryID OUTPUT;

    INSERT INTO Courses (CourseTitle, Description, InstructorID, CategoryID, ThumbnailPath, ResourceFilePath)
    VALUES (@CourseTitle, @Description, @InstructorID, @CategoryID, @ThumbnailPath, @ResourceFilePath);

    SELECT SCOPE_IDENTITY() AS NewCourseID; -- Return the ID of the newly created course
END;
GO

-- Stored Procedure to Get Course by ID
CREATE PROCEDURE sp_GetCourseByID
    @CourseID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        c.CourseID,
        c.CourseTitle,
        c.Description,
        c.ThumbnailPath,
        c.ResourceFilePath,
        c.CreationDate,
        c.LastUpdatedDate,
        u.UserID AS InstructorID,
        u.FirstName AS InstructorFirstName,
        u.LastName AS InstructorLastName,
        cat.CategoryID,
        cat.CategoryName
    FROM Courses c
    INNER JOIN Users u ON c.InstructorID = u.UserID
    INNER JOIN Categories cat ON c.CategoryID = cat.CategoryID
    WHERE c.CourseID = @CourseID;
END;
GO

-- Stored Procedure to Record a New Attempt
CREATE PROCEDURE sp_CreateAttempt
    @UserID INT,
    @CourseID INT,
    @Score INT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Attempts (UserID, CourseID, Score)
    VALUES (@UserID, @CourseID, @Score);

    SELECT SCOPE_IDENTITY() AS NewAttemptID; -- Return the ID of the newly created attempt
END;
GO

-- Stored Procedure for Leaderboard (Highest Score per Course Category)
CREATE PROCEDURE sp_GetLeaderboard
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ROW_NUMBER() OVER (PARTITION BY cat.CategoryName ORDER BY a.Score DESC, u.FirstName, u.LastName) as Ranking,
        cat.CategoryName,
        u.UserID,
        u.FirstName,
        u.LastName,
        c.CourseTitle,
        a.Score,
        a.AttemptDate
    FROM Attempts a
    INNER JOIN Users u ON a.UserID = u.UserID
    INNER JOIN Courses c ON a.CourseID = c.CourseID
    INNER JOIN Categories cat ON c.CategoryID = cat.CategoryID
    ORDER BY cat.CategoryName, Ranking;
END;
GO