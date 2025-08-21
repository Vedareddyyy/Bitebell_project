using System.ComponentModel.DataAnnotations;

namespace BiteBell.Models
{
    public class Order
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
