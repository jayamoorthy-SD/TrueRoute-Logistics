using System.ComponentModel.DataAnnotations;

namespace TrueRoute_Logistics.Models
{
    public class Shipment
    {
        public int Id { get; set; }

        public string TrackingNumber { get; set; }

        public string Source { get; set; }

        public string Destination { get; set; }

        public decimal Weight { get; set; }

        public DateTime ShipmentDate { get; set; }

        public int CustomerId { get; set; }

        public Customer Customer { get; set; }
    }
}