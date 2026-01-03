namespace Project.Models
{
    public class Bouquet : Product
    {
        private string occasion;
        private List<Flower> flowers;

        public string Occasion
        {
            get
            {
                return occasion;
            }
            set
            {
                occasion = value;
            }
        }
        public List<Flower> Flowers
        {
            get
            {
                return flowers;
            }
            set
            {
                flowers = value;
            }
        }
        public Bouquet() : base()
        {
            occasion = "";
            flowers = new List<Flower>();
        }
    }
}
