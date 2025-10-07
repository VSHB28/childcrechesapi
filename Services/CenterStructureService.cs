using ChildCreches.Data;
using ChildCreches.Interfaces;
using ChildCreches.Models;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Services;

public class CenterStructureService : ICenterStructureService
{
    private readonly ApplicationDbContext _context;

    public CenterStructureService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CenterStructure>> GetAllCentersAsync()
    {
        return await _context.CenterStructures
            .Include(c => c.State)
            .Include(c => c.District)
            .Include(c => c.Block)
            .Include(c => c.Gp)
            .Include(c => c.Village)
            .ToListAsync();
    }

    public async Task<CenterStructure?> GetCenterByIdAsync(int centerId)
    {
        return await _context.CenterStructures
            .Include(c => c.State)
            .Include(c => c.District)
            .Include(c => c.Block)
            .Include(c => c.Gp)
            .Include(c => c.Village)
            .FirstOrDefaultAsync(c => c.CentreId == centerId);
    }

    public async Task<CenterStructure> CreateCenterAsync(CenterStructure center)
    {
        center.CreatedDate = DateOnly.FromDateTime(DateTime.UtcNow);
        _context.CenterStructures.Add(center);
        await _context.SaveChangesAsync();
        return center;
    }

    public async Task<CenterStructure?> UpdateCenterAsync(int centerId, CenterStructure center)
    {
        var existingCenter = await _context.CenterStructures.FindAsync(centerId);
        if (existingCenter == null)
            return null;

        existingCenter.CentreCode = center.CentreCode;
        existingCenter.CentreName = center.CentreName;
        existingCenter.PartnerId = center.PartnerId;
        existingCenter.CentreRegionId = center.CentreRegionId;
        existingCenter.CenterModelTypeId = center.CenterModelTypeId;
        existingCenter.StateId = center.StateId;
        existingCenter.DistrictId = center.DistrictId;
        existingCenter.BlockId = center.BlockId;
        existingCenter.GpId = center.GpId;
        existingCenter.VillageId = center.VillageId;
        existingCenter.CenterSetting = center.CenterSetting;
        existingCenter.CenterSubSetting = center.CenterSubSetting;
        existingCenter.CenterCapacity = center.CenterCapacity;
        existingCenter.LastUpdatedDate = DateOnly.FromDateTime(DateTime.UtcNow);
        existingCenter.UpdatedBy = center.UpdatedBy;
        existingCenter.CentreStatus = center.CentreStatus;

        await _context.SaveChangesAsync();
        return existingCenter;
    }

    public async Task<bool> DeleteCenterAsync(int centerId)
    {
        var center = await _context.CenterStructures.FindAsync(centerId);
        if (center == null)
            return false;

        _context.CenterStructures.Remove(center);
        await _context.SaveChangesAsync();
        return true;
    }
}