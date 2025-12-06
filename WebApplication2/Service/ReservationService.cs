using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;
using WebApplication2.Service.Interfaces;

namespace WebApplication2.Service
{
    public class ReservationService : IReservationService
    {
        private readonly ApplicationDbContext _context;

        public ReservationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Unit?> GetAvailableUnitAsync(int unitId)
        {
            return await _context.Units
                .Include(u => u.Branch)
                .FirstOrDefaultAsync(u => u.UnitID == unitId && u.Status == "Available");
        }


        public async Task<bool> CreateReservation(Reservation reservation)
        {
            var unit = await _context.Units.FirstOrDefaultAsync(u => u.UnitID == reservation.UnitID);
            if (unit == null || unit.Status != "Available")
                return false;

            reservation.Status = "Reserved";
            reservation.CalculateTotal();

            _context.Reservations.Add(reservation);

            unit.Status = "Reserved";
            _context.Units.Update(unit);

            await _context.SaveChangesAsync();
            return true;


        }
        public async Task<bool> ConfirmReservationPaymentAsync(int reservationId)
        {
            var reservation = await _context.Reservations
                .Include(r => r.Unit)
                .FirstOrDefaultAsync(r => r.ReservationID == reservationId);

            if (reservation == null)
                return false;

            reservation.Status = "Reserved"; 
            if (reservation.Unit != null)
                reservation.Unit.Status = "Occupied"; 

            _context.Reservations.Update(reservation);
            if (reservation.Unit != null)
                _context.Units.Update(reservation.Unit);

            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<List<Reservation>> GetUserReservation(string userId)
        {
            return await _context.Reservations
                .Where(r => r.UserID == userId)
                .Include(u => u.Unit)
                .ThenInclude(u => u.Branch)
                .ToListAsync();
        }
        public async Task<bool> CancelReservation(int reservationId)
        {
            var reservation = await _context.Reservations
                .Include(r => r.Unit)
                .FirstOrDefaultAsync(r => r.ReservationID == reservationId);

            if (reservation == null)
                return false;

            _context.Reservations.Remove(reservation);

            if (reservation.Unit != null)
                reservation.Unit.Status = "Available";

            await _context.SaveChangesAsync();
            return true;
        }


    }
}
