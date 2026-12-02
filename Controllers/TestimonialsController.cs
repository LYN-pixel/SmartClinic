using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Models;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Content;

namespace SmartClinic.Controllers;

// Admin CRUD for the testimonials shown on the Home page
[Authorize(Roles = RoleNames.Admin)]
public class TestimonialsController : Controller
{
    private const int PageSize = 10;

    private readonly IContentAdminService _content;

    public TestimonialsController(IContentAdminService content)
    {
        _content = content;
    }

    // GET /Testimonials?search=doctor&visibility=hidden&page=2
    [HttpGet]
    public async Task<IActionResult> Index(string? search, string? visibility, int page = 1)
    {
        var model = new TestimonialIndexViewModel
        {
            Search = search,
            Visibility = visibility,
            Result = await _content.SearchTestimonialsAsync(search, visibility, page, PageSize)
        };
        return View(model);
    }

    [HttpGet]
    public IActionResult Create() => View(new TestimonialFormViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TestimonialFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _content.CreateTestimonialAsync(model);

        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _content.GetTestimonialForEditAsync(id);
        if (model is null)
            return NotFound();

        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TestimonialFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _content.UpdateTestimonialAsync(model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.Field ?? string.Empty, result.Message);
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _content.DeleteTestimonialAsync(id);

        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
