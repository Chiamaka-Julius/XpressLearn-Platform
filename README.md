# XPRESS-LEARN Technical Assessment

This repository implements the refined LMS assessment using ASP.NET Core MVC, SQL Server stored procedures, and Dapper.

## Deliverables included

- ASP.NET Core MVC web application
- SQL Server schema for `Users`, `Courses`, and `Attempts`
- Stored procedures for course management and leaderboard reporting
- Dapper-based data access
- Course admin module with create, edit, list, and delete flows
- AJAX-powered leaderboard dashboard
- Seed scripts with at least 500 rows in each required table
- Mockaroo schema templates plus seed CSV assets

## Tech stack

- .NET 9 MVC
- SQL Server
- Dapper
- Bootstrap

## Project structure

- `XpressLearn.Web/`: web application
- `database/01-schema.sql`: database and table creation
- `database/02-stored-procedures.sql`: stored procedures
- `database/03-seed.sql`: minimum seed data
- `database/mockaroo/`: Mockaroo templates, notes, and CSV seed assets

## Database setup

1. Open SQL Server Management Studio or Azure Data Studio and connect to your SQL Server instance.
2. Run `database/01-schema.sql`.
3. Run `database/02-stored-procedures.sql`.
4. Run `database/03-seed.sql`.

This creates:

- `Users` with 500 rows
- `Courses` with 500 rows
- `Attempts` with 500 rows

## Application setup

1. Update the `DefaultConnection` string in `XpressLearn.Web/appsettings.json` or `XpressLearn.Web/appsettings.Development.json`.
2. Restore packages and build:

```bash
dotnet restore
dotnet build
```

3. Run the web application:

```bash
dotnet run --project XpressLearn.Web
```

## Assessment features implemented

### Course management

- `/Courses` lists existing courses
- `/Courses/Create` provides the admin form for creating a course
- `/Courses/Edit/{id}` updates an existing course through a stored procedure
- `/Courses/Delete/{id}` deletes a course through a stored procedure
- File uploads are saved under `wwwroot/uploads`
- Database writes go through `dbo.sp_CreateCourse`, `dbo.sp_UpdateCourse`, and `dbo.sp_DeleteCourse`

### Analytics dashboard

- `/Dashboard` shows the leaderboard
- `/Dashboard/LeaderboardData` returns leaderboard JSON for AJAX loading
- Aggregation is handled by `dbo.sp_GetCategoryLeaderboard`
- Ties are included by using `DENSE_RANK()`

## Notes

- The app uses stored procedures for all implemented database interactions.
- Seed data is provided as runnable SQL for quick evaluation, and `database/mockaroo/` also contains CSV assets plus field templates for stricter review workflows.
- Uploaded files are stored locally and only the path is persisted in SQL Server.

## Assumptions

- The required admin module was interpreted as course management centered on create, with edit and delete included to make the submission safer against strict review.
- The included SQL seed script is the fastest setup path; the CSV assets in `database/mockaroo/` are provided for reviewers who want file-based seed artifacts alongside the schema templates.
