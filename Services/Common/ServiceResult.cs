namespace SmartClinic.Services.Common;

/// <summary>
/// Result of a service operation. Business-rule failures (email taken, wrong password...)
/// are normal outcomes, so services return a result instead of throwing exceptions.
/// </summary>
public class ServiceResult
{
    public bool Succeeded { get; private init; }
    public string Message { get; private init; } = string.Empty;

    /// <summary>Optional name of the form field the message belongs to (e.g. "Email").</summary>
    public string? Field { get; private init; }

    public static ServiceResult Ok(string message = "") =>
        new() { Succeeded = true, Message = message };

    public static ServiceResult Fail(string message, string? field = null) =>
        new() { Succeeded = false, Message = message, Field = field };
}
