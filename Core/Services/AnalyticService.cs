using ProductManagment.Core.Models;

namespace ProductManagment.Core.Services;

public class AnalyticService
{
    private List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Laptop", Price = 999.99m, Category = Category.Electronics },
        new Product { Id = 2, Name = "T-Shirt", Price = 19.99m, Category = Category.Clothing },
        new Product { Id = 3, Name = "Vacuum Cleaner", Price = 149.99m, Category = Category.HomeAppliances },
        new Product { Id = 4, Name = "Novel", Price = 9.99m, Category = Category.Books },
        new Product { Id = 5, Name = "Action Figure", Price = 29.99m, Category = Category.Toys }
    };
    public List<Product> GetProducts()
    {
        return _products;
    }

    public List<Product> GetProductsByCategory(Category category)
    {
        return _products.Where(p=>p.Category==category).ToList();
    }
    public List<Product> GetProductsByPrice(decimal price)
    {
        return _products
            .Where(product => product.Price > price)
            .ToList();
    }
    public List<Product> GetProductsByPriceDescending()
    {
        return _products
            .OrderByDescending(product => product.Price)
            .ToList();
    }
    
    public IEnumerable<Product?> GetMostExpensiveProductByCategory()
    {
        return _products
            .GroupBy(product => product.Category)
            .Select(group => group.MaxBy(product => product.Price));
    }
    
    public IEnumerable<object> GetTotalPriceByCategory()
    {
        return _products
            .GroupBy(product => product.Category)
            .Select(group => new
            {
                Category = group.Key,
                TotalPrice = group.Sum(product => product.Price)
            });
    }
}