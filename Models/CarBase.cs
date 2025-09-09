namespace VehicleCollector.Models
{
    public class CarBase
    {
        public string Type { get; set; } // "$type" fra JSON
        public int CarId { get; set; }
        public string CarName { get; set; }
        public int CarYear { get; set; }
        public int CarPrice { get; set; }
        public string CarModelName { get; set; }
    }
}