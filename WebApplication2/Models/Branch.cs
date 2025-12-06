using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class Branch
    {
        [Key]
        public int BranchID { get; set; }

        [Required(ErrorMessage = "Branch Name is required")]
        [MaxLength(100)]
        public string BranchName { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Location { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }

        public ICollection<Unit> Units { get; set; } = new List<Unit>();
    }
}
