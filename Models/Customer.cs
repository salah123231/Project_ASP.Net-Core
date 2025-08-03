namespace Soqia_Application.Models
{
    public class Customer
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public string? Phone { get; set; }

        public string? Address { get; set; }

        public string? UserName { get; set; }

        public int AreaId { get; set; }

        public Area? Area { get; set; }

        public ICollection<Order>? Orders { get; set; }
    }
}
