using System.ComponentModel.DataAnnotations;

namespace BiteBell.OrderStatusAPI.Models
{
    public class OrderStatusDTO
    {
        [Key]
        public int StatusId { get; set; }

        [Required]
        public int OrderId { get; set; }  // 🔗 FK to Order

        [Required]
        public string CurrentStatus { get; set; }  // e.g., Preparing, Ready, Delivered

        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
