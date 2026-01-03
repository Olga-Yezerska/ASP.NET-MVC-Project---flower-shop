namespace Project.Models
{
    public class Flower : Product
    {
        private string color;
        private string type;
        private float stemLength;

        public string Color
        {
            get
            {
                return color;
            }
            set
            {
                color = value;
            }
        }
        public string Type
        {
            get
            {
                return type;
            }
            set
            {
                type = value;
            }
        }
        public float StemLength
        {
            get
            {
                return stemLength;
            }
            set
            {
                stemLength = value;
            }
        }
        public Flower() : base()
        {
            color = "";
            type = "";
            stemLength = 0.0f;
        }
    }
}
