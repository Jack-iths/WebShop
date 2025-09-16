using WebShop.ProductData;

namespace WebShop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> inventory = new List<Product>();

            bool running = true;

            while (running)
            {
                Console.WriteLine("=== Weon Webshop Admin Panel ===");
                Console.WriteLine("[1]. Lägg till produkt");
                Console.WriteLine("[2]. Lista produkter");
                Console.WriteLine("[3]. Antal produkter");
                Console.WriteLine("[4]. Totalt värde");
                Console.WriteLine("[5]. Ändra global rabatt");
                Console.WriteLine("[6]. Avsluta");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddProductMenu(inventory);
                        break;
                    case 2:
                        ListProducts(inventory);
                        break;
                    case 3:
                        Console.WriteLine(Product.TotalCount);
                        break;
                    case 4:
                        Console.WriteLine($"The total Value of your inventory is {CalculateTotalValue(inventory)}");
                        break;
                    case 5:
                        ChangeGlobalDiscount();
                        Console.WriteLine("Discount is applied to all the products");
                        break;
                    case 6:
                        Console.WriteLine("Du valde 6");
                        break;
                    default:
                        Console.WriteLine("Felaktigt val");
                        break;
                }
            }
            static void AddProductMenu(List<Product> inventory)
            {
                Console.WriteLine("[1]. Book");
                Console.WriteLine("[2]. Electronics");
                Console.WriteLine("[3]. Clothing");

                int choice = int.Parse(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        Book b = new Book();
                        FillCommonFields(b);
                        Console.Write("Author");
                        b.Author = Console.ReadLine();
                        inventory.Add(b);

                        break;
                    case 2:
                        Electronics e = new Electronics();
                        FillCommonFields(e);
                        e.WarrantyYears = int.Parse(Console.ReadLine());
                        inventory.Add(e);
                        break;
                    case 3:
                        Clothing c = new Clothing();
                        FillCommonFields(c);
                        c.Size = Console.ReadLine();
                        inventory.Add(c);
                        break;
                }

            }
            static void FillCommonFields(Product p)
            {
                Console.WriteLine("Name: ");
                p.Name = Console.ReadLine();
                Console.Write("Brand: ");
                p.Brand = (Console.ReadLine());
                Console.Write("price: ");
                p.Price = double.Parse(Console.ReadLine());
            }

            static void ListProducts(List<Product> products)
            {
                foreach (Product p in products)
                {
                    Console.WriteLine(p.ProductInformation);
                }
            }
            static double CalculateTotalValue(List<Product> products)
            {
                double sum = 0;
                foreach (Product p in products)
                {
                    sum += p.Price;
                }
                return sum;
            }

            static void ChangeGlobalDiscount()
            {
                Console.WriteLine("New discount in %: ");
                double percent = double.Parse(Console.ReadLine());
                Product.SetGlobalDiscountPercent(percent);
            }
        }
    }
}
