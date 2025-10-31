using System;
using System.Collections.Generic;
using System.Linq;
using Task4_ConsoleApp_Product_Inventory_Reporting_System;

class Program
{
    static List<Product> products = new List<Product>();
    static List<Customer> customers = new List<Customer>();

    static void Main()
    {
        SeedProducts();
        SeedCustomers();

        bool exit = false;
        while (!exit)
        {
            Console.WriteLine("\n===== Product Inventory Reporting System =====");
            Console.WriteLine("1. View All Products");
            Console.WriteLine("2. Filter: Low Stock (Quantity < 5)");
            Console.WriteLine("3. Order: Sort by Category then Price");
            Console.WriteLine("4. Group: Total Stock Value per Category");
            Console.WriteLine("5. Aggregate: Cheapest & Most Expensive per Category");
            Console.WriteLine("6. Join: Apply Category Discounts");
            Console.WriteLine("7. View Customers");
            Console.WriteLine("8. Exit");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1": ViewAllProducts(); break;
                case "2": FilterLowStock(); break;
                case "3": SortByCategoryAndPrice(); break;
                case "4": GroupByCategory(); break;
                case "5": AggregateCategoryStats(); break;
                case "6": JoinWithDiscounts(); break;
                case "7": ViewCustomers(); break;
                case "8": exit = true; Console.WriteLine("Exiting... Goodbye!"); break;
                default: Console.WriteLine("Invalid choice. Try again!"); break;
            }
        }
    }

    // 🔹 Seed sample products
    static void SeedProducts()
    {
        products = new List<Product>
        {
            new Product{ Id=1, Name="Laptop", Category="Electronics", Price=75000, Quantity=10 },
            new Product{ Id=2, Name="Headphones", Category="Electronics", Price=2500, Quantity=3 },
            new Product{ Id=3, Name="Smartphone", Category="Electronics", Price=45000, Quantity=8 },
            new Product{ Id=4, Name="Rice", Category="Groceries", Price=60, Quantity=50 },
            new Product{ Id=5, Name="Sugar", Category="Groceries", Price=45, Quantity=2 },
            new Product{ Id=6, Name="Shirt", Category="Clothing", Price=1500, Quantity=6 },
            new Product{ Id=7, Name="Jeans", Category="Clothing", Price=2500, Quantity=4 },
            new Product{ Id=8, Name="Milk", Category="Groceries", Price=30, Quantity=12 },
            new Product{ Id=9, Name="Jacket", Category="Clothing", Price=3500, Quantity=3 },
            new Product{ Id=10, Name="TV", Category="Electronics", Price=55000, Quantity=5 }
        };
    }

    // 🔹 Seed customers
    static void SeedCustomers()
    {
        customers = new List<Customer>
        {
            new Customer{ Id=1, Name="Alice" },
            new Customer{ Id=2, Name="Bob" },
            new Customer{ Id=3, Name="Charlie" },
            new Customer{ Id=4, Name="David" },
            new Customer{ Id=5, Name="Eva" }
        };
    }

    // 🔹 View all products
    static void ViewAllProducts()
    {
        Console.WriteLine("===== All Products =====");
        foreach (var p in products)
        {
            Console.WriteLine($"ID: {p.Id}, Name: {p.Name}, Category: {p.Category}, Price: Rs.{p.Price}, Quantity: {p.Quantity}");
        }
    }

    // 🔹 Filter: Quantity < 5
    static void FilterLowStock()
    {
        var lowStock = products.Where(p => p.Quantity < 5);

        Console.WriteLine("===== Low Stock Products (Quantity < 5) =====");
        foreach (var p in lowStock)
        {
            Console.WriteLine($"Name: {p.Name}, Category: {p.Category}, Quantity: {p.Quantity}");
        }
    }

    // 🔹 Order: by Category then Price
    static void SortByCategoryAndPrice()
    {
        var sorted = products.OrderBy(p => p.Category).ThenBy(p => p.Price);

        Console.WriteLine("===== Products Sorted by Category then Price =====");
        foreach (var p in sorted)
        {
            Console.WriteLine($"{p.Category,-12} | {p.Name,-15} | Price: Rs.{p.Price,-8} | Qty: {p.Quantity}");
        }
    }

    // 🔹 Group: total stock value per category
    static void GroupByCategory()
    {
        var grouped = products.GroupBy(p => p.Category)
            .Select(g => new
            {
                Category = g.Key,
                TotalStockValue = g.Sum(p => p.Price * p.Quantity)
            });

        Console.WriteLine("===== Total Stock Value by Category =====");
        foreach (var item in grouped)
        {
            Console.WriteLine($"{item.Category,-12} | Total Stock Value: Rs.{item.TotalStockValue}");
        }
    }

    // 🔹 Aggregate: Most expensive and cheapest product per category
    static void AggregateCategoryStats()
    {
        var stats = products.GroupBy(p => p.Category)
            .Select(g => new
            {
                Category = g.Key,
                MostExpensive = g.OrderByDescending(p => p.Price).First(),
                Cheapest = g.OrderBy(p => p.Price).First()
            });

        Console.WriteLine("===== Category Price Statistics =====");
        foreach (var s in stats)
        {
            Console.WriteLine($"\nCategory: {s.Category}");
            Console.WriteLine($"  Most Expensive: {s.MostExpensive.Name} (Rs.{s.MostExpensive.Price})");
            Console.WriteLine($"  Cheapest: {s.Cheapest.Name} (Rs.{s.Cheapest.Price})");
        }
    }

    // 🔹 Join: Category discounts
    static void JoinWithDiscounts()
    {
        var discounts = new List<(string Category, decimal DiscountPercent)>
        {
            ("Electronics", 10),
            ("Groceries", 5),
            ("Clothing", 15)
        };

        var discountedProducts = products
            .Join(discounts,
                  p => p.Category,
                  d => d.Category,
                  (p, d) => new
                  {
                      p.Name,
                      p.Category,
                      p.Price,
                      d.DiscountPercent,
                      DiscountedPrice = p.Price - (p.Price * d.DiscountPercent / 100)
                  });

        Console.WriteLine("===== Products with Discounted Prices =====");
        Console.WriteLine($"{"Category",-12} | {"Product",-15} | {"Price",-10} | {"Discount",-10} | {"After Discount",-15}");
        foreach (var item in discountedProducts)
        {
            Console.WriteLine($"{item.Category,-12} | {item.Name,-15} | Rs.{item.Price,-10} | {item.DiscountPercent}% off  | Rs.{item.DiscountedPrice:F2}");
        }
    }

    // 🔹 View 5 customers
    static void ViewCustomers()
    {
        Console.WriteLine("===== Customer List =====");
        foreach (var c in customers)
        {
            Console.WriteLine($"ID: {c.Id}, Name: {c.Name}");
        }
    }
}
