using Microsoft.EntityFrameworkCore;
using SmartClinic.Data;
using SmartClinic.Models;
using SmartClinic.Services.Common;
using SmartClinic.Services.Interfaces;
using SmartClinic.ViewModels.Specialties;

namespace SmartClinic.Services;

public class SpecialtyService : ISpecialtyService
{
    private readonly ClinicDbContext _db;

    public SpecialtyService(ClinicDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<SpecialtyListItemViewModel>> SearchAsync(string? searchTerm, int page, int pageSize)
    {
        return await _db.Specialties
            .AsNoTracking()
            .Where(s => string.IsNullOrEmpty(searchTerm) || s.Name.Contains(searchTerm.Trim()))
            .OrderBy(s => s.Name)
            .Select(s => new SpecialtyListItemViewModel
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                IconOrImagePath = s.IconOrImagePath,
                IsActive = s.IsActive,
                DoctorCount = s.Doctors.Count
            })
            .ToPagedResultAsync(page, pageSize);
    }

    public async Task<SpecialtyListItemViewModel?> GetDetailsAsync(int id)
    {
        return await _db.Specialties
            .AsNoTracking()
            .Where(s => s.Id == id)
            .Select(s => new SpecialtyListItemViewModel
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                IconOrImagePath = s.IconOrImagePath,
                IsActive = s.IsActive,
                DoctorCount = s.Doctors.Count
            })
            .FirstOrDefaultAsync();
    }

    public async Task<SpecialtyFormViewModel?> GetForEditAsync(int id)
    {
        return await _db.Specialties
            .AsNoTracking()
            .Where(s => s.Id == id)
            .Select(s => new SpecialtyFormViewModel
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                IconOrImagePath = s.IconOrImagePath,
                IsActive = s.IsActive
            })
            .FirstOrDefaultAsync();
    }

    public async Task<ServiceResult> CreateAsync(SpecialtyFormViewModel model)
    {
        bool nameExists = await _db.Specialties.AnyAsync(s => s.Name.ToLower() == model.Name.Trim().ToLower());

        if (nameExists)
        {
            return ServiceResult.Fail("A specialty with this name already exists.", nameof(SpecialtyFormViewModel.Name));
        }

        var specialty = new Specialty
        {
            Name = model.Name.Trim(),
            Description = model.Description,
            IconOrImagePath = model.IconOrImagePath,
            IsActive = model.IsActive
        };

        await _db.Specialties.AddAsync(specialty);
        await _db.SaveChangesAsync();

        return ServiceResult.Ok("Specialty created successfully.");
    }

    public async Task<ServiceResult> UpdateAsync(SpecialtyFormViewModel model)
    {
        // TODO 1: load the specialty by model.Id. If missing: Fail("Specialty not found.")
        // TODO 2: trim the name and check duplicates, IGNORING this specialty's own id
        // TODO 3: copy the form values onto the entity and SaveChangesAsync (same DbUpdateException handling as Create)
        // TODO 4: return Ok
        var specialty = await _db.Specialties.FindAsync(model.Id);
        if (specialty == null)
        {
            return ServiceResult.Fail("Specialty not found.");
        }
        bool nameExists = await _db.Specialties.AnyAsync(s => s.Id != model.Id && s.Name.ToLower() == model.Name.Trim().ToLower());
        if (nameExists)
        {
            return ServiceResult.Fail("A specialty with this name already exists.", nameof(SpecialtyFormViewModel.Name));
        }

        specialty.Name = model.Name.Trim();
        specialty.Description = model.Description;
        specialty.IconOrImagePath = model.IconOrImagePath;
        specialty.IsActive = model.IsActive;

        await _db.SaveChangesAsync();

        return ServiceResult.Ok("Specialty updated successfully.");
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var specialty = await _db.Specialties.FindAsync(id);
        if (specialty == null)
        {
            return ServiceResult.Fail("Specialty not found.");
        }
        int doctorCount = await _db.Doctors.CountAsync(d => d.SpecialtyId == id);
        
        if (doctorCount > 0)
        {
            return ServiceResult.Fail($"Cannot delete specialty because it is linked to {doctorCount} doctor(s). Consider deactivating it instead.");
        }
        
        _db.Specialties.Remove(specialty);
        await _db.SaveChangesAsync();

        return ServiceResult.Ok("Specialty deleted successfully.");
    }
}
