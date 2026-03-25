IF DB_ID('XpressLearnDb') IS NULL
BEGIN
    CREATE DATABASE XpressLearnDb;
END
GO

USE XpressLearnDb;
GO

IF OBJECT_ID('dbo.Attempts', 'U') IS NOT NULL DROP TABLE dbo.Attempts;
IF OBJECT_ID('dbo.Courses', 'U') IS NOT NULL DROP TABLE dbo.Courses;
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL DROP TABLE dbo.Users;
GO

CREATE TABLE dbo.Users
(
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(80) NOT NULL,
    LastName NVARCHAR(80) NOT NULL,
    Email NVARCHAR(180) NOT NULL UNIQUE,
    RoleName NVARCHAR(40) NOT NULL,
    Department NVARCHAR(100) NULL,
    Bio NVARCHAR(400) NULL,
    CreatedAtUtc DATETIME2 NOT NULL CONSTRAINT DF_Users_CreatedAtUtc DEFAULT SYSUTCDATETIME()
);
GO

CREATE TABLE dbo.Courses
(
    CourseId INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(150) NOT NULL,
    Description NVARCHAR(2000) NOT NULL,
    CategoryName NVARCHAR(80) NOT NULL,
    InstructorId INT NOT NULL,
    DifficultyLevel NVARCHAR(30) NOT NULL,
    DurationInMinutes INT NOT NULL,
    ThumbnailPath NVARCHAR(260) NULL,
    ResourceFilePath NVARCHAR(260) NULL,
    CreatedAtUtc DATETIME2 NOT NULL CONSTRAINT DF_Courses_CreatedAtUtc DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Courses_Users FOREIGN KEY (InstructorId) REFERENCES dbo.Users(UserId)
);
GO

CREATE TABLE dbo.Attempts
(
    AttemptId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    CourseId INT NOT NULL,
    ProgressPercent DECIMAL(5,2) NOT NULL,
    Score DECIMAL(8,2) NOT NULL,
    StartedAtUtc DATETIME2 NOT NULL,
    CompletedAtUtc DATETIME2 NULL,
    StatusName NVARCHAR(30) NOT NULL,
    CreatedAtUtc DATETIME2 NOT NULL CONSTRAINT DF_Attempts_CreatedAtUtc DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Attempts_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId),
    CONSTRAINT FK_Attempts_Courses FOREIGN KEY (CourseId) REFERENCES dbo.Courses(CourseId)
);
GO

CREATE INDEX IX_Courses_CategoryName ON dbo.Courses(CategoryName);
CREATE INDEX IX_Courses_InstructorId ON dbo.Courses(InstructorId);
CREATE INDEX IX_Attempts_UserId_CourseId ON dbo.Attempts(UserId, CourseId);
CREATE INDEX IX_Attempts_CourseId ON dbo.Attempts(CourseId);
GO
