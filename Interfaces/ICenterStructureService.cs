using ChildCreches.Models;

namespace ChildCreches.Interfaces;

public interface ICenterStructureService
{
    Task<IEnumerable<CenterStructure>> GetAllCentersAsync();
    Task<CenterStructure?> GetCenterByIdAsync(int centerId);
    Task<CenterStructure> CreateCenterAsync(CenterStructure center);
    Task<CenterStructure?> UpdateCenterAsync(int centerId, CenterStructure center);
    Task<bool> DeleteCenterAsync(int centerId);
}