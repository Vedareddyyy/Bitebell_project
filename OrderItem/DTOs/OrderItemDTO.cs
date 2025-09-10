using System.ComponentModel.DataAnnotations;

namespace BiteBell.OrderItemAPI.Models
{
    public class OrderItemDTO
    {
        [Key]
        public int OrderItemId { get; set; }

        [Required]
        public int OrderId { get; set; }     // FK → Order

        [Required]
        public int ItemId { get; set; }      // FK → MenuItem

        [Required]
        public int Quantity { get; set; }

        public decimal PriceAtOrderTime { get; set; }
    }
}
