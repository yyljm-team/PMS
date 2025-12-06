using WebApplication2.Models;
namespace WebApplication2.Models {

    public class Reservation
    {
        public int ReservationID { get; set; }

        public int UnitID { get; set; }
        public Unit? Unit { get; set; }

        public string UserID { get; set; }
        public ApplicationUser? User { get; set; }

        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }

        public decimal TotalAmount { get; set; }

        // New standardized reservation lifecycle
        public string Status { get; set; } = "PendingPayment";

        public bool IsPaid { get; set; } = false;

        // NEW — to store payments
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();

        public void CalculateTotal()
        {
            if (Unit != null)
            {
                int days = (CheckOutDate - CheckInDate).Days;
                if (days < 1) days = 1;

                TotalAmount = Unit.PricePerNight * days;
            }
        }
    }
}
