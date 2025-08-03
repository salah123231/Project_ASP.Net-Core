using System.ComponentModel.DataAnnotations;

namespace Soqia_Application.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Customer")]
        [Required]
        public int CustomerId { get; set; }

        public Customer? Customer { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
        public int Quantity { get; set; }

        [Display(Name = "Order Date")]
        [DataType(DataType.Date)]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [MaxLength(50)]
        public string? Status { get; set; }

        [Display(Name = "Driver")]
        [Required]
        public int DriverId { get; set; }

        public Driver? Driver { get; set; }
        public ICollection<DeliveryTask> DeliveryTasks { get; set; }
    }
}
