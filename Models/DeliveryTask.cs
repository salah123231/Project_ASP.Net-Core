namespace Soqia_Application.Models
{
    public class DeliveryTask
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; }

        public int DriverId { get; set; }
        public Driver Driver { get; set; }

        public DateTime DeliveryDate { get; set; }
        public string Status { get; set; }
    }
}
