using SmartClinic.Models;

namespace SmartClinic.Services.Common;

public class LoginResult
{
    public bool Succeeded { get; private init; }
    public string Message { get; private init; } = string.Empty;

    /// <summary>The logged-in user (with Role loaded). Only set when Succeeded is true.</summary>
    public User? User { get; private init; }

    public static LoginResult Ok(User user) =>
        new() { Succeeded = true, User = user };

    public static LoginResult Fail(string message) =>
        new() { Succeeded = false, Message = message };
}
