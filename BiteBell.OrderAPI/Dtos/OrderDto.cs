using System.ComponentModel.DataAnnotations;

namespace BiteBell.OrderAPI.DTOs
{
    public class OrderDTO
    {
        [Key]
        public int OrderId { get; set; }

        [Required]
        public Guid UserId { get; set; }     // FK → User (customer)

        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required]
        public string Status { get; set; }

        public decimal TotalAmount { get; set; }

        [Required]
        public string PaymentStatus { get; set; }
    }
}
