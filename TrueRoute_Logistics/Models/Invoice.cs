using System.ComponentModel.DataAnnotations.Schema;

namespace TrueRoute_Logistics.Models
{
    public class Invoice
    {
        public int Id { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public DateTime InvoiceDate { get; set; }

        public int ShipmentId { get; set; }

        public Shipment Shipment { get; set; }
    }
}