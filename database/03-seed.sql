USE XpressLearnDb;
GO

SET NOCOUNT ON;

DELETE FROM dbo.Attempts;
DELETE FROM dbo.Courses;
DELETE FROM dbo.Users;
GO

;WITH Numbers AS
(
    SELECT TOP (500)
        ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS NumberValue
    FROM sys.all_objects
)
INSERT INTO dbo.Users
(
    FirstName,
    LastName,
    Email,
    RoleName,
    Department,
    Bio,
    CreatedAtUtc
)
SELECT
    CHOOSE(((n.NumberValue - 1) % 10) + 1, 'Ada', 'Chiamaka', 'Damilola', 'Emeka', 'Fatima', 'Grace', 'Ifeanyi', 'Mariam', 'Tobi', 'Zainab'),
    CONCAT(CHOOSE(((n.NumberValue - 1) % 8) + 1, 'Johnson', 'Okafor', 'Bello', 'Mensah', 'Adebayo', 'Nwosu', 'Ibrahim', 'Udo'), n.NumberValue),
    CONCAT('user', FORMAT(n.NumberValue, '0000'), '@xpresslearn.dev'),
    CASE
        WHEN n.NumberValue <= 80 THEN 'Instructor'
        WHEN n.NumberValue <= 95 THEN 'Admin'
        ELSE 'Student'
    END,
    CHOOSE(((n.NumberValue - 1) % 6) + 1, 'Engineering', 'Operations', 'Finance', 'Learning', 'Product', 'Support'),
    CONCAT('Professional learner profile #', n.NumberValue, ' generated for assessment seeding.'),
    DATEADD(DAY, -n.NumberValue, SYSUTCDATETIME())
FROM Numbers n;
GO

;WITH Numbers AS
(
    SELECT TOP (500)
        ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS NumberValue
    FROM sys.all_objects
),
Instructors AS
(
    SELECT UserId, ROW_NUMBER() OVER (ORDER BY UserId) AS RowNumber
    FROM dbo.Users
    WHERE RoleName = 'Instructor'
)
INSERT INTO dbo.Courses
(
    Title,
    Description,
    CategoryName,
    InstructorId,
    DifficultyLevel,
    DurationInMinutes,
    ThumbnailPath,
    ResourceFilePath,
    CreatedAtUtc
)
SELECT
    CONCAT(
        CHOOSE(((n.NumberValue - 1) % 10) + 1, 'Modern', 'Practical', 'Advanced', 'Applied', 'Strategic', 'Core', 'Foundational', 'Accelerated', 'Hands-On', 'Executive'),
        ' ',
        CHOOSE(((n.NumberValue - 1) % 10) + 1, 'SQL', 'C#', 'Leadership', 'UX', 'Finance', 'Cloud', 'Security', 'Data', 'Product', 'Communication'),
        ' Mastery ',
        n.NumberValue
    ),
    CONCAT('Assessment seed course ', n.NumberValue, ' covering practical learning outcomes and LMS reporting use cases.'),
    CHOOSE(((n.NumberValue - 1) % 8) + 1, 'Software Engineering', 'Data Analytics', 'Product Management', 'Design', 'Cybersecurity', 'Finance', 'Operations', 'Leadership'),
    i.UserId,
    CHOOSE(((n.NumberValue - 1) % 3) + 1, 'Beginner', 'Intermediate', 'Advanced'),
    45 + ((n.NumberValue - 1) % 8) * 15,
    CONCAT('/uploads/sample-thumbnail-', ((n.NumberValue - 1) % 12) + 1, '.png'),
    CONCAT('/uploads/sample-resource-', ((n.NumberValue - 1) % 20) + 1, '.pdf'),
    DATEADD(MINUTE, -n.NumberValue * 35, SYSUTCDATETIME())
FROM Numbers n
INNER JOIN Instructors i ON i.RowNumber = ((n.NumberValue - 1) % 80) + 1;
GO

;WITH Numbers AS
(
    SELECT TOP (500)
        ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS NumberValue
    FROM sys.all_objects
)
INSERT INTO dbo.Attempts
(
    UserId,
    CourseId,
    ProgressPercent,
    Score,
    StartedAtUtc,
    CompletedAtUtc,
    StatusName
)
SELECT
    96 + ((n.NumberValue - 1) % 405),
    1 + ((n.NumberValue - 1) % 500),
    CAST(50 + ((n.NumberValue - 1) % 51) AS DECIMAL(5,2)),
    CAST(55 + ((n.NumberValue * 7) % 46) AS DECIMAL(8,2)),
    DATEADD(DAY, -((n.NumberValue - 1) % 90), SYSUTCDATETIME()),
    DATEADD(HOUR, 2 + ((n.NumberValue - 1) % 9), DATEADD(DAY, -((n.NumberValue - 1) % 90), SYSUTCDATETIME())),
    CASE
        WHEN n.NumberValue % 5 = 0 THEN 'Completed'
        WHEN n.NumberValue % 3 = 0 THEN 'In Progress'
        ELSE 'Completed'
    END
FROM Numbers n;
GO
