using Microsoft.EntityFrameworkCore;
using SmartClinic.Data;
using SmartClinic.Models;
using SmartClinic.Services.Common;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Content;

namespace SmartClinic.Services;

public class ContactMessageService : IContactMessageService
{
    private readonly ClinicDbContext _db;

    public ContactMessageService(ClinicDbContext db)
    {
        _db = db;
    }

    public async Task<ServiceResult> SubmitAsync(ContactFormViewModel model)
    {
        _db.ContactMessages.Add(new ContactMessage
        {
            FullName = model.FullName.Trim(),
            Email = model.Email.Trim().ToLowerInvariant(),
            Subject = model.Subject.Trim(),
            Message = model.Message.Trim(),
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();

        return ServiceResult.Ok("Thank you! Your message was sent. We will get back to you soon.");
    }

    public async Task<PagedResult<ContactMessageItemViewModel>> SearchAsync(
        string? search, string? status, int page, int pageSize)
    {
        var query = _db.ContactMessages.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(m =>
                m.FullName.Contains(term) || m.Email.Contains(term) ||
                m.Subject.Contains(term) || m.Message.Contains(term));
        }

        if (status == "unread")
            query = query.Where(m => !m.IsRead);
        else if (status == "read")
            query = query.Where(m => m.IsRead);

        return await query
            .OrderByDescending(m => m.CreatedAt)
            .Select(m => new ContactMessageItemViewModel
            {
                Id = m.Id,
                FullName = m.FullName,
                Email = m.Email,
                Subject = m.Subject,
                Message = m.Message,
                IsRead = m.IsRead,
                CreatedAt = m.CreatedAt
            })
            .ToPagedResultAsync(page, pageSize);
    }

    public Task<int> CountUnreadAsync() => _db.ContactMessages.CountAsync(m => !m.IsRead);

    public async Task<ContactMessageItemViewModel?> GetAndMarkReadAsync(int id)
    {
        var message = await _db.ContactMessages.FirstOrDefaultAsync(m => m.Id == id);
        if (message is null)
            return null;

        if (!message.IsRead)
        {
            message.IsRead = true;
            await _db.SaveChangesAsync();
        }

        return new ContactMessageItemViewModel
        {
            Id = message.Id,
            FullName = message.FullName,
            Email = message.Email,
            Subject = message.Subject,
            Message = message.Message,
            IsRead = message.IsRead,
            CreatedAt = message.CreatedAt
        };
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var message = await _db.ContactMessages.FirstOrDefaultAsync(m => m.Id == id);
        if (message is null)
            return ServiceResult.Fail("Message not found.");

        _db.ContactMessages.Remove(message);
        await _db.SaveChangesAsync();

        return ServiceResult.Ok("Message deleted.");
    }
}
