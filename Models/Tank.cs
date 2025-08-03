namespace Soqia_Application.Models
{
    public class Tank
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int Capacity { get; set; }
        public string? WaterType { get; set; }
        public decimal PricePerBarrel { get; set; }
        public int AreaId { get; set; }

        public Area? Area { get; set; }
    }
}
