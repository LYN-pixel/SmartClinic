using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Models;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Content;

namespace SmartClinic.Controllers;

public class HomeController : Controller
{
    private readonly ISiteContentService _content;
    private readonly IContactMessageService _messages;

    public HomeController(ISiteContentService content, IContactMessageService messages)
    {
        _content = content;
        _messages = messages;
    }

    // GET /   (public)
    public async Task<IActionResult> Index()
    {
        var model = await _content.GetHomePageAsync();
        return View(model);
    }

    // POST /Home/Contact   (the form in the Contact section)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact(ContactFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var home = await _content.GetHomePageAsync(model);
            return View("Index", home);
        }

        var result = await _messages.SubmitAsync(model);

        TempData["Success"] = result.Message;
        return RedirectToAction("Index", "Home", null, "contact");
    }

    // The general error page: used by UseExceptionHandler for every unexpected failure.
    // It shows a friendly message and a reference number, never a stack trace.
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    // Used by UseStatusCodePagesWithReExecute for page requests that end without a body (404, 400, 405 ...).
    // Named HttpStatus because a method called StatusCode would hide the base class method.
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult HttpStatus(int code)
    {
        Response.StatusCode = code;     // the browser still receives the real status code

        if (code == 404)
            return View("NotFound");

        return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
