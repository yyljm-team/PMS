using System.ComponentModel.DataAnnotations.Schema;
namespace WebApplication2.Models
{
    public class Payment
    {
        public int PaymentID { get; set; }

        public int ReservationID { get; set; }
        public Reservation Reservation { get; set; }

        public string? PaymentMethod { get; set; }  // "Credit Card" or "PayPal"
        public DateTime PaymentDate { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        public string PaymentStatus { get; set; } = "Completed";
    }
}
