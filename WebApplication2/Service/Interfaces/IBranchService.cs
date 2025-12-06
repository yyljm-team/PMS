using WebApplication2.Models;

namespace WebApplication2.Service.Interfaces
{
    public interface IBranchService
    {
        Task<List<Branch>> GetBranches(string? search);
        Task<Branch?> GetBranchDetail(int id);
        Task CreateBranch(Branch branch);
        Task<Branch?> GetBranchById(int id);
        Task<bool> UpdateBranch(Branch branch);
        Task<Branch?> GetBranchForDelete(int id);
        Task<bool> DeleteBranchAsync(int id);
    }
}
