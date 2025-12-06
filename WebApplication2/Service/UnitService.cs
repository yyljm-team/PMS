using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;
using WebApplication2.Service.Interfaces;

namespace WebApplication2.Service
{
    public class UnitService : IUnitService
    {
        private readonly ApplicationDbContext _context;

        public UnitService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Unit>> GetAllUnits()
        {
            return await _context.Units
                .Include(u => u.Branch)
                .ToListAsync();
        }

        public async Task<List<Branch>> GetAllBranches()
        {
            return await _context.Branches.ToListAsync();
        }

        public List<string> GetStatuses()
        {
            return new List<string> { "Available", "Reserved", "Occupied", "Maintenance" };
        }

        public List<string> GetTypes()
        {
            return new List<string> { "Single", "Suite", "Apartment" };
        }

        public async Task CreateUnit(Unit unit, List<IFormFile>? unitImages, IWebHostEnvironment env)
        {
            var imagePaths = new List<string>();

            if (unitImages != null && unitImages.Count > 0)
            {
                var folderPath = Path.Combine(env.WebRootPath, "images/units");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                foreach (var image in unitImages)
                {
                    var fileName = Guid.NewGuid() + Path.GetExtension(image.FileName);
                    var filePath = Path.Combine(folderPath, fileName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    await image.CopyToAsync(stream);

                    imagePaths.Add("/images/units/" + fileName);
                }

                unit.ImageUrl = string.Join(",", imagePaths);
            }

            _context.Units.Add(unit);
            await _context.SaveChangesAsync();
        }

        public async Task<Unit?> GetUnitByIdAsync(int id)
        {
            return await _context.Units.FindAsync(id);
        }

        public async Task<bool> UpdateUnitAsync(
    int id,
    Unit updatedUnit,
    List<IFormFile>? newImages,
    IWebHostEnvironment env,
    List<string>? imagesToDelete = null)
        {
            var unit = await _context.Units.FindAsync(id);
            if (unit == null)
                return false;

            unit.UnitNumber = updatedUnit.UnitNumber;
            unit.Type = updatedUnit.Type;
            unit.PricePerNight = updatedUnit.PricePerNight;
            unit.Status = updatedUnit.Status;
            unit.BranchID = updatedUnit.BranchID;

            var oldImages = unit.ImageUrl?
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList()
                ?? new List<string>();

            if (imagesToDelete != null && imagesToDelete.Count > 0)
            {
                foreach (var img in imagesToDelete)
                {
                    oldImages.Remove(img);

                    var physicalPath = Path.Combine(env.WebRootPath, img.TrimStart('/'));
                    if (File.Exists(physicalPath))
                    {
                        File.Delete(physicalPath);
                    }
                }
            }

            if (newImages != null && newImages.Count > 0)
            {
                var folderPath = Path.Combine(env.WebRootPath, "images/units");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                foreach (var image in newImages)
                {
                    var fileName = Guid.NewGuid() + Path.GetExtension(image.FileName);
                    var filePath = Path.Combine(folderPath, fileName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    await image.CopyToAsync(stream);

                    oldImages.Add("/images/units/" + fileName);
                }
            }

            unit.ImageUrl = string.Join(",", oldImages);

            await _context.SaveChangesAsync();
            return true;
        }



        public async Task<Unit?> GetUnitDetailsAsync(int id)
        {
            return await _context.Units
                .Include(u => u.Branch)
                .FirstOrDefaultAsync(u => u.UnitID == id);
        }

        public async Task<Unit?> GetUnitForDelete(int id)
        {
            return await _context.Units
                .Include(u => u.Branch)
                .Include(u => u.Reservations)
                .FirstOrDefaultAsync(u => u.UnitID == id);
        }

        public async Task<(bool Success, string? Error)> DeleteUnitAsync(int id)
        {
            var unit = await _context.Units
                .Include(u => u.Reservations)
                .FirstOrDefaultAsync(u => u.UnitID == id);

            if (unit == null)
                return (false, "NotFound");

            if (unit.Reservations.Any())
                return (false, "HasReservations");

            _context.Units.Remove(unit);
            await _context.SaveChangesAsync();
            return (true, null);
        }

        public async Task<List<Unit>> GetAllUnitsForUserAsync()
        {
            return await _context.Units
                .Include(u => u.Branch)
                .ToListAsync();
        }
    }
}
