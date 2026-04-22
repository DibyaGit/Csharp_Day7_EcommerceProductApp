namespace EcommerceProductApp
{
    class Product
    {
        private string name = "";
        private decimal price = 0;
        private int quantity = 0;

        public string Name
        {
            get { return name; }
            set { name = value ?? ""; }
        }

        public decimal Price
        {
            get { return price; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Error: Price cannot be negative");
                }
                else
                {
                    price = value;
                }
            }
        }

        public int Quantity
        {
            get { return quantity; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Error: Quantity cannot be negative");
                }
                else
                {
                    quantity = value;
                }
            }
        }

        public Product(string name, decimal price, int quantity)
        {
            this.name = name ?? "";
            Price = price;
            Quantity = quantity;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Product: {name}, Price: ${price}, Quantity: {quantity}");
        }
    }
}
