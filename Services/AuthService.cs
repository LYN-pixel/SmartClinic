using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartClinic.Data;
using SmartClinic.Models;
using SmartClinic.Services.Common;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Account;

namespace SmartClinic.Services;

public class AuthService : IAuthService
{
    private const string EmailTakenMessage = "This email is already registered.";

    private readonly ClinicDbContext _db;
    private readonly IPasswordHasher<User> _hasher;

    public AuthService(ClinicDbContext db, IPasswordHasher<User> hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    // ---------------------------------------------------------------- Register
    public async Task<ServiceResult> RegisterPatientAsync(RegisterViewModel model)
    {
        var email = NormalizeEmail(model.Email);

        if (await _db.Users.AnyAsync(u => u.Email == email))
            return ServiceResult.Fail(EmailTakenMessage, nameof(RegisterViewModel.Email));

        // The view model already checks this, but the server never trusts the browser
        var dateOfBirth = DateOnly.FromDateTime(model.DateOfBirth!.Value);
        if (dateOfBirth >= DateOnly.FromDateTime(DateTime.Today))
            return ServiceResult.Fail("Date of birth must be in the past.", nameof(RegisterViewModel.DateOfBirth));

        var user = new User
        {
            FullName = model.FullName.Trim(),
            Email = email,
            Phone = model.Phone.Trim(),
            RoleId = RoleNames.PatientId,      // set by the server, never by the form
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = _hasher.HashPassword(user, model.Password);

        // Saving the patient also saves its user, in one transaction
        _db.Patients.Add(new Patient
        {
            User = user,
            DateOfBirth = dateOfBirth,
            Gender = model.Gender!.Value
        });

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Two people registering the same email at the same moment: the unique index stops the second one
            if (await _db.Users.AnyAsync(u => u.Email == email))
                return ServiceResult.Fail(EmailTakenMessage, nameof(RegisterViewModel.Email));
            throw;
        }

        return ServiceResult.Ok("Registration successful. You can now log in.");
    }

    // ------------------------------------------------------------------- Login
    public async Task<LoginResult> LoginAsync(string email, string password)
    {
        const string invalid = "Invalid email or password.";   // same text for unknown email and wrong password

        var normalized = NormalizeEmail(email);

        var user = await _db.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == normalized);

        if (user is null)
            return LoginResult.Fail(invalid);

        var check = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        if (check == PasswordVerificationResult.Failed)
            return LoginResult.Fail(invalid);

        // Correct password but blocked account: refuse (BR-13)
        if (!user.IsActive)
            return LoginResult.Fail("Your account is deactivated. Please contact the clinic.");

        return LoginResult.Ok(user);
    }

    // --------------------------------------------------------- Change password
    public async Task<ServiceResult> ChangePasswordAsync(int userId, ChangePasswordViewModel model)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId && u.IsActive);
        if (user is null)
            return ServiceResult.Fail("User not found.");

        var check = _hasher.VerifyHashedPassword(user, user.PasswordHash, model.CurrentPassword);
        if (check == PasswordVerificationResult.Failed)
            return ServiceResult.Fail("Current password is incorrect.", nameof(ChangePasswordViewModel.CurrentPassword));

        if (model.CurrentPassword == model.NewPassword)
            return ServiceResult.Fail("The new password must be different from the current one.",
                                      nameof(ChangePasswordViewModel.NewPassword));

        user.PasswordHash = _hasher.HashPassword(user, model.NewPassword);
        await _db.SaveChangesAsync();

        return ServiceResult.Ok("Your password was changed.");
    }

    // ------------------------------------------------------------------ Helper
    public Task<bool> IsUserActiveAsync(int userId) =>
        _db.Users.AnyAsync(u => u.Id == userId && u.IsActive);

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
