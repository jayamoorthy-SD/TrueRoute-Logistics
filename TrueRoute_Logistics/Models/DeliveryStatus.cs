namespace TrueRoute_Logistics.Models
{
    public class DeliveryStatus
    {
        public int Id { get; set; }

        public string Status { get; set; }

        public DateTime DeliveryDate { get; set; }

        public int ShipmentId { get; set; }

        public Shipment Shipment { get; set; }
    }
}