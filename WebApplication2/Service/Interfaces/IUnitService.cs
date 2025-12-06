using WebApplication2.Models;

namespace WebApplication2.Service.Interfaces
{
    public interface IUnitService
    {
        Task<List<Unit>> GetAllUnits();
        Task<List<Branch>> GetAllBranches();
        List<string> GetStatuses();
        List<string> GetTypes();

        // دعم رفع أكثر من صورة
        Task CreateUnit(Unit unit, List<IFormFile>? unitImages, IWebHostEnvironment env);

        Task<Unit?> GetUnitByIdAsync(int id);

        Task<bool> UpdateUnitAsync(
            int id,
            Unit updatedUnit,
            List<IFormFile>? newImages,
            IWebHostEnvironment env,
            List<string>? imagesToDelete = null);

        Task<Unit?> GetUnitDetailsAsync(int id);
        Task<Unit?> GetUnitForDelete(int id);

        Task<(bool Success, string? Error)> DeleteUnitAsync(int id);

        Task<List<Unit>> GetAllUnitsForUserAsync();
    }
}
