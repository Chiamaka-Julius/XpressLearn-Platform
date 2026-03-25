using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace XpressLearn.Web.ViewModels;

public sealed class CreateCourseViewModel
{
    public int CourseId { get; set; }

    [Required]
    [StringLength(150)]
    [Display(Name = "Course title")]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    [Display(Name = "Short description")]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    [Display(Name = "Category")]
    public string CategoryName { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Instructor")]
    public int InstructorId { get; set; }

    [Required]
    [StringLength(30)]
    [Display(Name = "Difficulty level")]
    public string DifficultyLevel { get; set; } = "Beginner";

    [Range(1, 500)]
    [Display(Name = "Duration (minutes)")]
    public int DurationInMinutes { get; set; } = 90;

    [Display(Name = "Thumbnail or learning resource")]
    public IFormFile? Upload { get; set; }

    public string? ExistingFilePath { get; set; }

    public IReadOnlyList<SelectListItem> Instructors { get; set; } = [];
    public IReadOnlyList<SelectListItem> Categories { get; set; } = [];
}
