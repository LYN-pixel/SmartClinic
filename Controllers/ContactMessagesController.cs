using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Models;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Content;

namespace SmartClinic.Controllers;

// The admin inbox for messages sent through the public contact form
[Authorize(Roles = RoleNames.Admin)]
public class ContactMessagesController : Controller
{
    private const int PageSize = 10;

    private readonly IContactMessageService _messages;

    public ContactMessagesController(IContactMessageService messages)
    {
        _messages = messages;
    }

    // GET /ContactMessages?search=holiday&status=unread&page=2
    [HttpGet]
    public async Task<IActionResult> Index(string? search, string? status, int page = 1)
    {
        var model = new ContactMessageIndexViewModel
        {
            Search = search,
            Status = status,
            UnreadCount = await _messages.CountUnreadAsync(),
            Result = await _messages.SearchAsync(search, status, page, PageSize)
        };
        return View(model);
    }

    // GET /ContactMessages/Details/5   (opening a message marks it as read)
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var model = await _messages.GetAndMarkReadAsync(id);
        if (model is null)
            return NotFound();

        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _messages.DeleteAsync(id);

        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
