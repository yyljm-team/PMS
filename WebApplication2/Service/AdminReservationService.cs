using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Service
{
    public class AdminReservationService
    {

        private readonly ApplicationDbContext _context;

        public AdminReservationService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<Reservation>> GetAllReservationsAsync()
        {
            return await _context.Reservations
                .Include(r => r.Unit)
                .ThenInclude(u => u.Branch)
                .Include(r => r.User)
                .Include(r => r.Payments)
                .ToListAsync();
        }
    } 
}
