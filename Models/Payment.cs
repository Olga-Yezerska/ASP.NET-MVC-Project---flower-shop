namespace Project.Models
{
    public class Payment
    {
        protected int paymentId;
        private string method;
        private decimal amount;
        private DateTime paymentDate;
        private string status;
        private int orderId;

        private Order order;

        public int PaymentId
        {
            get
            {
                return paymentId;
            }
            set
            {
                paymentId = value;
            }
        }
        public string Method
        {
            get
            {
                return method;
            }
            set
            {
                method = value;
            }
        }
        public decimal? Amount
        {
            get;
            set;
        }
        public DateTime PaymentDate
        {
            get
            {
                return paymentDate;
            }
            set
            {
                paymentDate = value;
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
        public int? OrderId
        {
            get;
            set;
        }
        public Order Order
        {
            get
            {
                return order;
            }
            set
            {
                order = value;
            }
        }
        public Payment()
        {
            paymentId = 0;
            method = "";
            amount = 0m;
            paymentDate = DateTime.Now;
            status = "";
            orderId = 0;
        }
    }
}
