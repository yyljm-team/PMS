using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;
using WebApplication2.Service.Interfaces;

namespace WebApplication2.Controllers
{
    [Authorize(Roles = "User")]
    public class PaymentsController : Controller
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        
        [HttpGet]
        public async Task<IActionResult> Pay(int reservationId)
        {
            var reservation = await _paymentService.GetReservationForPayment(reservationId);

            if (reservation == null)
            {
                TempData["ErrorMessage"] = "Reservation not found.";
                return RedirectToAction("MyReservations", "UserReservations");
            }

            reservation.CalculateTotal();

            var payment = new Payment
            {
                ReservationID = reservation.ReservationID,
                Reservation = reservation,
                Amount = reservation.TotalAmount
            };

            return View(payment);
        }

        
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> Pay(int reservationId, string paymentMethod)
        {
            var reservation = await _paymentService.GetReservationForPayment(reservationId);

            if (reservation == null)
            {
                TempData["ErrorMessage"] = "Reservation not found.";
                return RedirectToAction("MyReservations", "UserReservations");
            }

            reservation.CalculateTotal();

            if (paymentMethod == "Credit Card")
            {
                var payment = new Payment
                {
                    ReservationID = reservation.ReservationID,
                    Reservation = reservation,
                    Amount = reservation.TotalAmount,
                    PaymentMethod = "Credit Card",
                    PaymentDate = DateTime.Now,
                    PaymentStatus = "Completed"
                };

                await _paymentService.CreatePaymentAsync(payment);
                await _paymentService.ConfirmReservationPaymentAsync(reservation.ReservationID);

                TempData["SuccessMessage"] = "Credit Card payment successful!";
                return RedirectToAction("MyReservations", "UserReservations");
            }

            if (paymentMethod == "PayPal")
                return RedirectToAction("PayPalSandbox", new { reservationId });

            TempData["ErrorMessage"] = "Invalid payment method.";
            return RedirectToAction("Pay", new { reservationId });
        }

        
        [HttpGet]
        public async Task<IActionResult> PayPalSandbox(int reservationId)
        {
            var reservation = await _paymentService.GetReservationForPayment(reservationId);

            if (reservation == null)
            {
                TempData["ErrorMessage"] = "Reservation not found.";
                return RedirectToAction("MyReservations", "UserReservations");
            }

            reservation.CalculateTotal();

            ViewBag.ReservationId = reservation.ReservationID;
            ViewBag.Amount = reservation.TotalAmount;

            return View();
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> PayPalSandboxConfirm(int reservationId)
        {
            var reservation = await _paymentService.GetReservationForPayment(reservationId);

            if (reservation == null)
            {
                TempData["ErrorMessage"] = "Reservation not found.";
                return RedirectToAction("MyReservations", "UserReservations");
            }

            reservation.CalculateTotal();

            var payment = new Payment
            {
                ReservationID = reservation.ReservationID,
                Reservation = reservation,
                Amount = reservation.TotalAmount,
                PaymentMethod = "PayPal",
                PaymentDate = DateTime.Now,
                PaymentStatus = "Completed"
            };

            await _paymentService.CreatePaymentAsync(payment);
            await _paymentService.ConfirmReservationPaymentAsync(reservation.ReservationID);

            TempData["SuccessMessage"] = "Payment completed via PayPal!";
            return RedirectToAction("MyReservations", "UserReservations");
        }
    }
}