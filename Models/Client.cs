namespace Project.Models
{
    public class Client : User
    {
        private string address;
        private List<Order> orders;

        public Client() : base()
        {
            address = "";
            orders = new List<Order>();
        }
        public IEnumerable<Order> Orders => orders.AsReadOnly();
        internal List<Order> OrdersInternal
        {
            get => orders;
            set => orders = value;
        }
        public string Address
        {
            get => address;
            set => address = value;
        }
    }
}
