using Microsoft.Extensions.DependencyInjection;
using ProductManagment.Core.Models;
using ProductManagment.Core.Services;

var services = new ServiceCollection();

services.AddSingleton<AnalyticService>();

var provider = services.BuildServiceProvider();

var analyticsService = provider.GetRequiredService<AnalyticService>();

while (true)
{
    Console.WriteLine("\n===== Product LINQ Analytics =====");
    Console.WriteLine("1. Filter Products by Category");
    Console.WriteLine("2. Filter Products by Minimum Price");
    Console.WriteLine("3. Sort Products by Price Descending");
    Console.WriteLine("4. Most Expensive Product by Category");
    Console.WriteLine("5. Total Price by Category");
    Console.WriteLine("6. Get All Products");
    Console.WriteLine("0. Exit");

    Console.Write("Enter your choice: ");
    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Enter Category: ");
            string category = Console.ReadLine()!;
            Enum.TryParse(category, true, out Category res);
            var products = analyticsService.GetProductsByCategory(res);

            foreach (var product in products)
            {
                Console.WriteLine($"{product.Name} - ₹{product.Price}");
            }
            break;

        case "2":
            Console.Write("Enter Minimum Price: ");

            if (decimal.TryParse(Console.ReadLine(), out decimal price))
            {
                var result = analyticsService.GetProductsByPrice(price);

                foreach (var product in result)
                {
                    Console.WriteLine($"{product.Name} - ₹{product.Price}");
                }
            }
            else
            {
                Console.WriteLine("Invalid Price");
            }
            break;

        case "3":
            var sorted = analyticsService.GetProductsByPriceDescending();

            foreach (var product in sorted)
            {
                Console.WriteLine($"{product.Name} - Rs{product.Price}");
            }
            break;

        case "4":
            var expensiveProducts = analyticsService.GetMostExpensiveProductByCategory();

            foreach (var product in expensiveProducts)
            {
                Console.WriteLine($"{product?.Category} - {product?.Name} - Rs{product?.Price}");
            }
            break;

        case "5":
            var totals = analyticsService.GetTotalPriceByCategory();

            foreach (var total in totals)
            {
                Console.WriteLine(total);
            }
            break;
        
        case "6":
            var allProducts = analyticsService.GetProducts();

            foreach (var product in allProducts)
            {
                Console.WriteLine($"{product.Name} - {product.Category} - ₹{product.Price}");
            }
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Invalid Choice");
            break;
    }
}