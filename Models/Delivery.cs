namespace Project.Models
{
    public class Delivery
    {
        protected int deliveryId;
        private string status;
        private DateTime deliveryDate;
        private int orderId;
        private int courierId;
        private string address;

        private Order order;
        private User courier;

        public int DeliveryId
        {
            get
            {
                return deliveryId;
            }
            set
            {
                deliveryId = value;
            }
        }
        public string Status
        {
            get
            {
                return status;
            }
            set
            {
                status = value;
            }
        }
        public DateTime DeliveryDate
        {
            get
            {
                return deliveryDate;
            }
            set
            {
                deliveryDate = value;
            }
        }
        public int OrderId
        {
            get
            {
                return orderId;
            }
            set
            {
                orderId = value;
            }
        }
        public int CourierId
        {
            get
            {
                return courierId;
            }
            set
            {
                courierId = value;
            }
        }
        public string Address
        {
            get
            {
                return address;
            }
            set
            {
                address = value;
            }
        }
        public Order? Order
        {
            get;
            set;
        }   
        public Delivery()
        {
            deliveryId = 0;
            status = "";
            deliveryDate = DateTime.Now;
            orderId = 0;
            courierId = 0;
            address = "";
        }
    }
}
