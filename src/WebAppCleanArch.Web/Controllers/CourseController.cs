using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebAppCleanArch.Application.Services;
using WebAppCleanArch.Domain.Entities;

namespace WebAppCleanArch.Web.Controllers;

public class CourseController : Controller
{
    private readonly CourseService _courseService;
    private readonly StudentService _studentService;

    public CourseController(CourseService courseService, StudentService studentService)
    {
        _courseService = courseService;
        _studentService = studentService;
    }

    public async Task<IActionResult> Index(string searchString)
    {
        var course = await _courseService.GetAllAsync(searchString);
        return View(course);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var course = await _courseService.GetByIdAsync(id.Value);

        if (course == null)
        {
            return NotFound();
        }

        return View(course);
    }

    public async Task<IActionResult> Create()
    {
        var students = await _studentService.GetAllAsync(string.Empty);
        ViewData["StudentId"] = new SelectList(students, "Id", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Title,StudentId")] Course course)
    {
        if (ModelState.IsValid)
        {
            await _courseService.AddAsync(course);
            TempData["Success"] = "Course created successfully.";
            return RedirectToAction(nameof(Index));
        }

        var students = await _studentService.GetAllAsync(null);
        ViewData["StudentId"] = new SelectList(students, "Id", "Name", course.StudentId);

        return View(course);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var course = await _courseService.GetByIdAsync(id.Value);

        if (course == null)
        {
            return NotFound();
        }

        var students = await _studentService.GetAllAsync(null);
        ViewData["StudentId"] = new SelectList(students, "Id", "Name", course.StudentId);

        return View(course);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,StudentId")] Course course)
    {
        if (id != course.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            await _courseService.UpdateAsync(course);
            TempData["Success"] = "Course updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        var students = await _studentService.GetAllAsync(null);
        ViewData["StudentId"] = new SelectList(students, "Id", "Name", course.StudentId);

        return View(course);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var course = await _courseService.GetByIdAsync(id.Value);

        if (course == null)
        {
            return NotFound();
        }

        return View(course);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _courseService.DeleteAsync(id);
        TempData["Success"] = "Course deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}