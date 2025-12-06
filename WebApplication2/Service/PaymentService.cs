using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;
using WebApplication2.Service.Interfaces;

namespace WebApplication2.Service
{
    public class PaymentService : IPaymentService
    {
        private readonly ApplicationDbContext _context;

        public PaymentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Reservation?> GetReservationForPayment(int reservationId)
        {
            return await _context.Reservations
                .Include(r => r.Unit)
                .ThenInclude(u => u.Branch)
                .FirstOrDefaultAsync(r => r.ReservationID == reservationId);
        }

        public async Task<bool> CreatePaymentAsync(Payment payment)
        {
            var reservation = await _context.Reservations
                .FirstOrDefaultAsync(r => r.ReservationID == payment.ReservationID);

            if (reservation == null)
                return false;

     
            _context.Payments.Add(payment);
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

            reservation.IsPaid = true;
            reservation.Status = "Paid";   

            if (reservation.Unit != null)
            {
                reservation.Unit.Status = "Reserved";
            }

            await _context.SaveChangesAsync();
            return true;
        }

    }
}
