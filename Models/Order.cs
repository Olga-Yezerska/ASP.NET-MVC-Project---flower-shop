namespace Project.Models
{
    public class Order
    {
        protected int orderId;
        private DateTime orderDate;
        private string status;
        private string address;
        private int clientId;
        private decimal totalAmount;

        private Client client;
        private Payment payment;
        private Delivery delivery;

        public int? OrderId { get; set; } // Було int OrderId
        public string? Status { get; set; }
        public DateTime? OrderDate { get; set; }
        public decimal? TotalAmount { get; set; }
        public string? Address { get; set; } 
        public int? ClientId
        {
            get;
            set;
        }
        public Client? Client { get; set; }
        public Payment? Payment { get; set; }
        public Delivery? Delivery { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; }
    }
}
