using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;
using WebApplication2.Service.Interfaces;

namespace WebApplication2.Service
{
    public class BranchService : IBranchService
    {
        private readonly ApplicationDbContext _context;

        public BranchService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<Branch>> GetBranches(string? search)
        {
            var query = _context.Branches
                .Include(b => b.Units)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(b => b.BranchName.Contains(search));
            }

            return await query.ToListAsync();
        }

        public async Task<Branch?> GetBranchDetail(int id)
        {
            return await _context.Branches
                .Include(b => b.Units)
                .FirstOrDefaultAsync(b => b.BranchID == id);
        }

        public async Task CreateBranch(Branch branch)
        {
            _context.Branches.Add(branch);
            await _context.SaveChangesAsync();
        }

        public async Task<Branch?> GetBranchById(int id)
        {
            return await _context.Branches.FindAsync(id);
        }

        public async Task<bool> UpdateBranch(Branch branch)
        {
            if (!await _context.Branches.AnyAsync(b => b.BranchID == branch.BranchID))
                return false;

            _context.Branches.Update(branch);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<Branch?> GetBranchForDelete(int id)
        {
            return await _context.Branches
                .Include(b => b.Units)
                .FirstOrDefaultAsync(b => b.BranchID == id);
        }

        public async Task<bool> DeleteBranchAsync(int id)
        {
            var branch = await _context.Branches.FindAsync(id);

            if (branch == null)
                return false;

            _context.Branches.Remove(branch);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
