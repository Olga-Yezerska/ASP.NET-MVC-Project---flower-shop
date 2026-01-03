namespace Project.Models
{
    public class Product
    {
        private string name;
        private string description;
        private decimal price;
        private int inStock;
        private bool isAvailable;
        public string? ImagePath 
        { 
            get; 
            set; 
        }
        public int ProductId
        {
            get;
            set;
        }
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                name = value;
            }
        }
        public string Description
        {
            get
            {
                return description;
            }
            set
            {
                description = value;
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
        public int InStock
        {
            get
            {
                return inStock;
            }
            set
            {
                inStock = value;
            }
        }
        public bool IsAvailable
        {
            get
            {
                return isAvailable;
            }
            set
            {
                isAvailable = value;
            }
        }
        public Product()
        { 
            name = string.Empty;
            description = string.Empty;
            price = 0m;
            inStock = 0;
            isAvailable = false;
        }
    }
}
