namespace Soqia_Application.Models
{
    public class Driver
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public string? PhoneNumber { get; set; }

        public ICollection<DeliveryTask>? Tasks { get; set; }

        public string? FullName => Name;
    }
}
