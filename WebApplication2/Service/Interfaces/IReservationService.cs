using WebApplication2.Models;

namespace WebApplication2.Service.Interfaces
{
    public interface IReservationService
    {
        Task<Unit?> GetAvailableUnitAsync(int unitId);
        Task<bool> CreateReservation(Reservation reservation);
        Task<List<Reservation>> GetUserReservation(string userId);
        Task<bool> CancelReservation(int reservationId);

        Task<bool> ConfirmReservationPaymentAsync(int reservationId);
    }
}
