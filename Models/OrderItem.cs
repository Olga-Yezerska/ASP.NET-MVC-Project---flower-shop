namespace Project.Models
{
    public class OrderItem
    {
        protected int orderItemId;
        private decimal price;
        private int quantity;
        private int orderId;
        private int productId;

        private Order order;
        private Product product;

        public int OrderItemId
        {
            get
            {
                return orderItemId;
            }
            set
            {
                orderItemId = value;
            }
        }
        public decimal Price
        {
            get
            {
                return price;
            }
            set
            {
                price = value;
            }
        }
        public int Quantity
        {
            get
            {
                return quantity;
            }
            set
            {
                quantity = value;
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
        public int ProductId
        {
            get
            {
                return productId;
            }
            set
            {
                productId = value;
            }
        }
        public Order? Order
        {
            get;
            set;
        }
        public Product? Product
        {
            get;
            set;
        }
        public OrderItem()
        {
            orderItemId = 0;
            price = 0m;
            quantity = 0;
            orderId = 0;
            productId = 0;
        }
    }
}
