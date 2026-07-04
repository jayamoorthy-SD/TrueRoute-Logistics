namespace TrueRoute_Logistics.Models
{
    public class Tracking
    {
        public int Id { get; set; }

        public string CurrentLocation { get; set; }

        public DateTime UpdatedTime { get; set; }

        public int ShipmentId { get; set; }

        public Shipment Shipment { get; set; }
    }
}