using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication2.Models
{
    public class Unit
    {
        [Key]
        public int UnitID { get; set; }

        [Required(ErrorMessage = "Unit Number is required")]
        [MaxLength(50)]
        public string UnitNumber { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Type { get; set; } // Single / Suite / Apartment

        [Column(TypeName = "decimal(10,2)")]
        public decimal PricePerNight { get; set; }

        [MaxLength(50)]
        public string? Status { get; set; } // Available / Reserved / Occupied / Maintenance

        // المسار للصورة
        [Column(TypeName = "nvarchar(max)")]
        public string? ImageUrl { get; set; }
        // هنا هيتخزن الصور كلها مفصولة بفواصل


        // العلاقة مع الفرع
        [Required(ErrorMessage = "Branch is required")]
        public int BranchID { get; set; }

        public Branch? Branch { get; set; } // navigation property optional

        // العلاقة مع الحجوزات
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
