using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using XpressLearn.Web.Infrastructure.Storage;
using XpressLearn.Web.Repositories;
using XpressLearn.Web.ViewModels;

namespace XpressLearn.Web.Controllers;

public sealed class CoursesController(ICourseRepository courseRepository, IFileStorageService fileStorageService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var courses = await courseRepository.GetCoursesAsync(cancellationToken);
        return View(courses);
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var model = await BuildCreateViewModelAsync(new CreateCourseViewModel(), cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateCourseViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            model = await BuildCreateViewModelAsync(model, cancellationToken);
            return View(model);
        }

        try
        {
            var filePath = await fileStorageService.SaveAsync(model.Upload, cancellationToken);
            var courseId = await courseRepository.CreateCourseAsync(model, filePath, cancellationToken);

            TempData["SuccessMessage"] = $"Course #{courseId} was created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            model = await BuildCreateViewModelAsync(model, cancellationToken);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var model = await courseRepository.GetCourseForEditAsync(id, cancellationToken);
        if (model is null)
        {
            return NotFound();
        }

        model = await BuildCreateViewModelAsync(model, cancellationToken);
        return View("Create", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CreateCourseViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            model = await BuildCreateViewModelAsync(model, cancellationToken);
            return View("Create", model);
        }

        try
        {
            var filePath = model.ExistingFilePath;
            if (model.Upload is not null)
            {
                filePath = await fileStorageService.SaveAsync(model.Upload, cancellationToken);
            }

            await courseRepository.UpdateCourseAsync(model, filePath, cancellationToken);
            TempData["SuccessMessage"] = $"Course #{model.CourseId} was updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            model = await BuildCreateViewModelAsync(model, cancellationToken);
            return View("Create", model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await courseRepository.DeleteCourseAsync(id, cancellationToken);
        TempData["SuccessMessage"] = $"Course #{id} was deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<CreateCourseViewModel> BuildCreateViewModelAsync(CreateCourseViewModel model, CancellationToken cancellationToken)
    {
        var instructors = await courseRepository.GetInstructorsAsync(cancellationToken);
        var categories = await courseRepository.GetCategoriesAsync(cancellationToken);

        model.Instructors = instructors
            .Select(instructor => new SelectListItem(
                $"{instructor.FullName} ({instructor.Email})",
                instructor.UserId.ToString(),
                instructor.UserId == model.InstructorId))
            .ToList();

        model.Categories = categories
            .Select(category => new SelectListItem(category, category, string.Equals(category, model.CategoryName, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        return model;
    }
}
