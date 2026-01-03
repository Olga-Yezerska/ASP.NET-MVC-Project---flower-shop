namespace Project.Models
{
    public class Courier : User
    {
        private string transport;
        private string status;

        public string Transport
        {
            get
            {
                return transport;
            }
            set
            {
                transport = value;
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
        public Courier() : base()
        {
            transport = "";
            status = "";
        }
    }
}
