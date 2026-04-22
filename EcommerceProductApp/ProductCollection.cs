namespace EcommerceProductApp
{
    class ProductCollection
    {
        private Product[] products;
        private int count;

        public ProductCollection(int size)
        {
            products = new Product[size];
            count = 0;
        }

        public void Add(Product product)
        {
            if (count < products.Length)
            {
                products[count] = product;
                count++;
            }
            else
            {
                Console.WriteLine("Collection is full");
            }
        }

        public int GetCount()
        {
            return count;
        }

        public Product? this[int index]
        {
            get
            {
                if (index >= 0 && index < count)
                {
                    return products[index];
                }
                return null;
            }
            set
            {
                if (index >= 0 && index < count && value != null)
                {
                    products[index] = value;
                }
                else
                {
                    Console.WriteLine("Invalid index");
                }
            }
        }
    }
}
