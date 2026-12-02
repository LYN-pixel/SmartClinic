using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Models;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Profiles;

namespace SmartClinic.Controllers;

// One page per role. Each action is protected for its own role, so typing another role's URL gives Access Denied.
// The user is always the LOGGED-IN user: there is no id in any URL or form.
[Authorize]
public class ProfileController : Controller
{
    private readonly IProfileService _profiles;

    public ProfileController(IProfileService profiles)
    {
        _profiles = profiles;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // ----------------------------------------------------------------- Doctor
    [Authorize(Roles = RoleNames.Doctor)]
    [HttpGet]
    public async Task<IActionResult> Doctor()
    {
        var model = await _profiles.GetDoctorAsync(CurrentUserId);
        if (model is null)
            return NotFound();

        return View(model);
    }

    [Authorize(Roles = RoleNames.Doctor)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Doctor(DoctorProfileFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await _profiles.FillDoctorReadOnlyAsync(CurrentUserId, model);
            return View(model);
        }

        var result = await _profiles.UpdateDoctorAsync(CurrentUserId, model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.Field ?? string.Empty, result.Message);
            await _profiles.FillDoctorReadOnlyAsync(CurrentUserId, model);
            return View(model);
        }

        await RefreshClaimsAsync(model.FullName.Trim(), null);
        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Doctor));
    }

    // ---------------------------------------------------------------- Patient
    [Authorize(Roles = RoleNames.Patient)]
    [HttpGet]
    public async Task<IActionResult> Patient()
    {
        var model = await _profiles.GetPatientAsync(CurrentUserId);
        if (model is null)
            return NotFound();

        return View(model);
    }

    [Authorize(Roles = RoleNames.Patient)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Patient(PatientProfileFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await _profiles.FillPatientReadOnlyAsync(CurrentUserId, model);
            return View(model);
        }

        var result = await _profiles.UpdatePatientAsync(CurrentUserId, model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.Field ?? string.Empty, result.Message);
            await _profiles.FillPatientReadOnlyAsync(CurrentUserId, model);
            return View(model);
        }

        await RefreshClaimsAsync(model.FullName.Trim(), null);
        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Patient));
    }

    // ------------------------------------------------------------------ Admin
    [Authorize(Roles = RoleNames.Admin)]
    [HttpGet]
    public async Task<IActionResult> Admin()
    {
        var model = await _profiles.GetAdminAsync(CurrentUserId);
        if (model is null)
            return NotFound();

        return View(model);
    }

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Admin(AdminProfileFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _profiles.UpdateAdminAsync(CurrentUserId, model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.Field ?? string.Empty, result.Message);
            return View(model);
        }

        await RefreshClaimsAsync(model.FullName.Trim(), model.Email.Trim().ToLowerInvariant());
        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Admin));
    }

    // ----------------------------------------------------------------- Helper
    /// <summary>
    /// The name in the navbar comes from the login cookie. Without this the old name would stay until the next login.
    /// The role claim is copied unchanged: a profile screen can never change a role.
    /// </summary>
    private async Task RefreshClaimsAsync(string fullName, string? email)
    {
        var scheme = CookieAuthenticationDefaults.AuthenticationScheme;
        var current = await HttpContext.AuthenticateAsync(scheme);

        var claims = User.Claims
            .Where(c => c.Type != ClaimTypes.Name && (email is null || c.Type != ClaimTypes.Email))
            .ToList();

        claims.Add(new Claim(ClaimTypes.Name, fullName));
        if (email is not null)
            claims.Add(new Claim(ClaimTypes.Email, email));

        await HttpContext.SignInAsync(
            scheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, scheme)),
            current.Properties);
    }
}
