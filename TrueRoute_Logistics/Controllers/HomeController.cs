using Microsoft.AspNetCore.Mvc;
using TrueRoute_Logistics.Data;
using TrueRoute_Logistics.ViewModels;

namespace TrueRoute_Logistics.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var dashboard = new DashboardViewModel
            {
                TotalCustomers = _context.Customers.Count(),

                TotalShipments = _context.Shipments.Count(),

                DeliveredShipments = _context.DeliveryStatuses
                    .Count(x => x.Status == "Delivered"),

                InTransitShipments = _context.DeliveryStatuses
                    .Count(x => x.Status == "In Transit"),

                TotalInvoices = _context.Invoices.Count(),

                TotalRevenue = _context.Invoices.Sum(x => x.Amount)
            };

            return View(dashboard);
        }
    }
}