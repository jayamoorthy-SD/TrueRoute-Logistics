using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TrueRoute_Logistics.Models;

namespace TrueRoute_Logistics.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Shipment> Shipments { get; set; }

        public DbSet<Tracking> Trackings { get; set; }

        public DbSet<DeliveryStatus> DeliveryStatuses { get; set; }

        public DbSet<Invoice> Invoices { get; set; }

        public DbSet<Notification> Notifications { get; set; }
    }
}