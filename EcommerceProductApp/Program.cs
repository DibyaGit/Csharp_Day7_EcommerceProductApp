namespace EcommerceProductApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ProductCollection inventory = new ProductCollection(10);

            Console.WriteLine("Welcome to Product Inventory System\n");

            Console.Write("How many products do you want to add? ");
            string? countInput = Console.ReadLine();
            int productCount = int.Parse(countInput ?? "0");

            for (int i = 0; i < productCount; i++)
            {
                Console.WriteLine($"\nProduct {i + 1}:");
                Console.Write("Enter product name: ");
                string? name = Console.ReadLine();

                Console.Write("Enter product price: ");
                string? priceInput = Console.ReadLine();
                decimal price = decimal.Parse(priceInput ?? "0");

                Console.Write("Enter product quantity: ");
                string? quantityInput = Console.ReadLine();
                int quantity = int.Parse(quantityInput ?? "0");

                Product product = new Product(name ?? "", price, quantity);
                inventory.Add(product);
            }

            Console.WriteLine("\n\nAll products in inventory:");
            for (int i = 0; i < inventory.GetCount(); i++)
            {
                Console.Write($"{i}: ");
                Product? p = inventory[i];
                if (p != null)
                {
                    p.DisplayInfo();
                }
            }

            Console.Write("\nDo you want to update any product? (yes/no): ");
            string? choice = Console.ReadLine();

            if (choice == "yes")
            {
                Console.Write("Enter product position to update: ");
                string? posInput = Console.ReadLine();
                int pos = int.Parse(posInput ?? "0");

                if (pos >= 0 && pos < inventory.GetCount())
                {
                    Console.Write("Enter new product name: ");
                    string? newName = Console.ReadLine();

                    Console.Write("Enter new price: ");
                    string? newPriceInput = Console.ReadLine();
                    decimal newPrice = decimal.Parse(newPriceInput ?? "0");

                    Console.Write("Enter new quantity: ");
                    string? newQtyInput = Console.ReadLine();
                    int newQty = int.Parse(newQtyInput ?? "0");

                    Product updated = new Product(newName ?? "", newPrice, newQty);
                    inventory[pos] = updated;

                    Console.WriteLine("\nProduct updated:");
                    Product? updatedProduct = inventory[pos];
                    if (updatedProduct != null)
                    {
                        updatedProduct.DisplayInfo();
                    }
                }
                else
                {
                    Console.WriteLine("Invalid position!");
                }
            }

            Console.Write("\nTest negative values? (yes/no): ");
            string? test = Console.ReadLine();

            if (test == "yes")
            {
                Console.Write("Enter product position to test: ");
                string? testPosInput = Console.ReadLine();
                int testPos = int.Parse(testPosInput ?? "0");

                if (testPos >= 0 && testPos < inventory.GetCount())
                {
                    Product? testProduct = inventory[testPos];
                    if (testProduct != null)
                    {
                        Console.WriteLine("\nTrying to set negative price on product at position " + testPos);
                        testProduct.Price = -50;
                        testProduct.DisplayInfo();

                        Console.WriteLine("\nTrying to set negative quantity on product at position " + testPos);
                        testProduct.Quantity = -10;
                        testProduct.DisplayInfo();
                    }
                }
                else
                {
                    Console.WriteLine("Invalid position! You only have " + inventory.GetCount() + " products.");
                }
            }

            Console.WriteLine("\n\nFinal inventory:");
            for (int i = 0; i < inventory.GetCount(); i++)
            {
                Console.Write($"{i}: ");
                Product? p = inventory[i];
                if (p != null)
                {
                    p.DisplayInfo();
                }
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
