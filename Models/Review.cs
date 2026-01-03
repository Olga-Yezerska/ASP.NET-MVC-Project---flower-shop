namespace Project.Models
{
    public class Review
    {
        protected int reviewId;
        private int rate;
        private string comment;
        private int clientId;

        private User client;

        public int ReviewId
        {
            get
            {
                return reviewId;
            }
            set
            {
                reviewId = value;
            }
        }
        public int Rate
        {
            get
            {
                return rate;
            }
            set
            {
                rate = value;
            }
        }
        public string Comment
        {
            get
            {
                return comment;
            }
            set
            {
                comment = value;
            }
        }
        public int ClientId
        {
            get
            {
                return clientId;
            }
            set
            {
                clientId = value;
            }
        }
        public User Client
        {
            get { return client; }
            set { client = value; }
        }
        public Review()
        {
            reviewId = 0;
            rate = 0;
            comment = "";
            clientId = 0;
        }
    }
}
