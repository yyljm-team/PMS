using WebApplication2.Models;

namespace WebApplication2.Service.Interfaces
{
    public interface IPaymentService
    {
        Task<Reservation?> GetReservationForPayment(int reservationId);
        Task<bool> CreatePaymentAsync(Payment payment);

        Task<bool> ConfirmReservationPaymentAsync(int reservationId);

    }
}
