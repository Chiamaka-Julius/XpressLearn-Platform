namespace XpressLearn.Web.Infrastructure.Data;

public static class StoredProcedures
{
    public const string CreateCourse = "dbo.sp_CreateCourse";
    public const string GetCourses = "dbo.sp_GetCourses";
    public const string GetCourseById = "dbo.sp_GetCourseById";
    public const string UpdateCourse = "dbo.sp_UpdateCourse";
    public const string DeleteCourse = "dbo.sp_DeleteCourse";
    public const string GetInstructors = "dbo.sp_GetInstructors";
    public const string GetCourseCategories = "dbo.sp_GetCourseCategories";
    public const string GetCategoryLeaderboard = "dbo.sp_GetCategoryLeaderboard";
}
