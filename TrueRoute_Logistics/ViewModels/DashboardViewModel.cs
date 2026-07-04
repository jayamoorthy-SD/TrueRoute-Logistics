namespace TrueRoute_Logistics.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalCustomers { get; set; }

        public int TotalShipments { get; set; }

        public int DeliveredShipments { get; set; }

        public int InTransitShipments { get; set; }

        public int TotalInvoices { get; set; }

        public decimal TotalRevenue { get; set; }
    }
}