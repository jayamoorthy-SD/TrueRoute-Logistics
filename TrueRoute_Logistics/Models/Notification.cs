namespace TrueRoute_Logistics.Models
{
    public class Notification
    {
        public int Id { get; set; }

        public string Message { get; set; }

        public bool IsRead { get; set; }

        public DateTime CreatedDate { get; set; }

        public int CustomerId { get; set; }

        public Customer Customer { get; set; }
    }
}