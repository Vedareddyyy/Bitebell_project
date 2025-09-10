using System.ComponentModel.DataAnnotations;

namespace BiteBell.PaymentAPI.Models
{
    public class PaymentDTO
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        public int OrderId { get; set; }  // 🔗 FK to Order

        [Required]
        public decimal AmountPaid { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.Now;

        [Required]
        public string PaymentMethod { get; set; }  // e.g., UPI, Card

        [Required]
        public string PaymentStatus { get; set; }  // e.g., Success, Failed
    }
}
