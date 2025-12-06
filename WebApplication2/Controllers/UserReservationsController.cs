using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApplication2.Models;
using WebApplication2.Service.Interfaces;

namespace WebApplication2.Controllers
{
    [Authorize(Roles = "User")]
    public class UserReservationsController : Controller
    {
        private readonly IReservationService _reservationService;

        public UserReservationsController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        
        [HttpGet]
        public async Task<IActionResult> Book(int id)
        {
            var unit = await _reservationService.GetAvailableUnitAsync(id);

            if (unit == null || unit.Status != "Available")
            {
                TempData["Info"] = "This unit is no longer available. View your reservations below.";
                return RedirectToAction("MyReservations");
            }

            var reservation = new Reservation
            {
                UnitID = unit.UnitID,
                Unit = unit,
                CheckInDate = DateTime.Today,
                CheckOutDate = DateTime.Today.AddDays(1),
                Status = "Reserved",
                UserID = User.FindFirstValue(ClaimTypes.NameIdentifier)
            };

            reservation.CalculateTotal();
            return View(reservation);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(Reservation reservation, string paymentType)
        {
            if (reservation.CheckInDate < DateTime.Today)
            {
                TempData["ErrorMessage"] = "Check-in date cannot be in the past.";
                return RedirectToAction("Book", new { id = reservation.UnitID });
            }

            reservation.UserID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            reservation.CalculateTotal();

            var success = await _reservationService.CreateReservation(reservation);

            if (!success)
            {
                TempData["ErrorMessage"] = "Unable to create reservation.";
                return RedirectToAction("Book", new { id = reservation.UnitID });
            }

            
            if (paymentType == "Cash")
            {
                await _reservationService.ConfirmReservationPaymentAsync(reservation.ReservationID);

                TempData["SuccessMessage"] = "Reservation confirmed with cash payment!";
                return RedirectToAction("MyReservations");
            }

            return RedirectToAction("Pay", "Payments", new { reservationId = reservation.ReservationID });
        }

       
        public async Task<IActionResult> MyReservations()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var reservations = await _reservationService.GetUserReservation(userId);
            return View(reservations);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelReservation(int reservationId)
        {
            var success = await _reservationService.CancelReservation(reservationId);

            TempData[success ? "SuccessMessage" : "ErrorMessage"] =
                success ? "Reservation cancelled successfully." : "Unable to cancel reservation.";

            return RedirectToAction("MyReservations");
        }
    }
}