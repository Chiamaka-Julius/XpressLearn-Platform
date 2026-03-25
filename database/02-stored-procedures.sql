USE XpressLearnDb;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetInstructors
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        UserId,
        CONCAT(FirstName, ' ', LastName) AS FullName,
        Email
    FROM dbo.Users
    WHERE RoleName = 'Instructor'
    ORDER BY FirstName, LastName;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetCourseCategories
AS
BEGIN
    SET NOCOUNT ON;

    SELECT DISTINCT CategoryName
    FROM dbo.Courses
    ORDER BY CategoryName;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_CreateCourse
    @Title NVARCHAR(150),
    @Description NVARCHAR(2000),
    @CategoryName NVARCHAR(80),
    @InstructorId INT,
    @DifficultyLevel NVARCHAR(30),
    @DurationInMinutes INT,
    @ThumbnailPath NVARCHAR(260) = NULL,
    @ResourceFilePath NVARCHAR(260) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Courses
    (
        Title,
        Description,
        CategoryName,
        InstructorId,
        DifficultyLevel,
        DurationInMinutes,
        ThumbnailPath,
        ResourceFilePath
    )
    VALUES
    (
        @Title,
        @Description,
        @CategoryName,
        @InstructorId,
        @DifficultyLevel,
        @DurationInMinutes,
        @ThumbnailPath,
        @ResourceFilePath
    );

    SELECT CAST(SCOPE_IDENTITY() AS INT);
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetCourses
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        c.CourseId,
        c.Title,
        c.CategoryName,
        CONCAT(u.FirstName, ' ', u.LastName) AS InstructorName,
        c.DifficultyLevel,
        c.ThumbnailPath,
        c.ResourceFilePath,
        c.CreatedAtUtc
    FROM dbo.Courses c
    INNER JOIN dbo.Users u ON u.UserId = c.InstructorId
    ORDER BY c.CreatedAtUtc DESC, c.CourseId DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetCourseById
    @CourseId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        c.CourseId,
        c.Title,
        c.Description,
        c.CategoryName,
        c.InstructorId,
        c.DifficultyLevel,
        c.DurationInMinutes,
        COALESCE(c.ResourceFilePath, c.ThumbnailPath) AS ExistingFilePath,
        c.CreatedAtUtc
    FROM dbo.Courses c
    WHERE c.CourseId = @CourseId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_UpdateCourse
    @CourseId INT,
    @Title NVARCHAR(150),
    @Description NVARCHAR(2000),
    @CategoryName NVARCHAR(80),
    @InstructorId INT,
    @DifficultyLevel NVARCHAR(30),
    @DurationInMinutes INT,
    @ThumbnailPath NVARCHAR(260) = NULL,
    @ResourceFilePath NVARCHAR(260) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Courses
    SET
        Title = @Title,
        Description = @Description,
        CategoryName = @CategoryName,
        InstructorId = @InstructorId,
        DifficultyLevel = @DifficultyLevel,
        DurationInMinutes = @DurationInMinutes,
        ThumbnailPath = @ThumbnailPath,
        ResourceFilePath = @ResourceFilePath
    WHERE CourseId = @CourseId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_DeleteCourse
    @CourseId INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Attempts
    WHERE CourseId = @CourseId;

    DELETE FROM dbo.Courses
    WHERE CourseId = @CourseId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetCategoryLeaderboard
AS
BEGIN
    SET NOCOUNT ON;

    WITH UserCategoryScores AS
    (
        SELECT
            c.CategoryName,
            a.UserId,
            SUM(a.Score) AS TotalScore,
            COUNT(DISTINCT a.CourseId) AS CourseCount,
            COUNT(*) AS AttemptCount
        FROM dbo.Attempts a
        INNER JOIN dbo.Courses c ON c.CourseId = a.CourseId
        GROUP BY
            c.CategoryName,
            a.UserId
    ),
    RankedScores AS
    (
        SELECT
            ucs.CategoryName,
            ucs.UserId,
            ucs.TotalScore,
            ucs.CourseCount,
            ucs.AttemptCount,
            DENSE_RANK() OVER (PARTITION BY ucs.CategoryName ORDER BY ucs.TotalScore DESC) AS ScoreRank
        FROM UserCategoryScores ucs
    )
    SELECT
        rs.CategoryName,
        rs.UserId,
        CONCAT(u.FirstName, ' ', u.LastName) AS FullName,
        u.Email,
        rs.TotalScore,
        rs.CourseCount,
        rs.AttemptCount
    FROM RankedScores rs
    INNER JOIN dbo.Users u ON u.UserId = rs.UserId
    WHERE rs.ScoreRank = 1
    ORDER BY rs.CategoryName, rs.FullName;
END
GO
