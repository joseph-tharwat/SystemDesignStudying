using SeperatedService.Entities;

namespace SeperatedService.Services
{
    public class ProductService : IProductService
    {
        private readonly List<Product> _products = new()
        {
            new Product { Id = 1, Name = "Laptop", Description = "High-performance laptop"},
            new Product { Id = 2, Name = "Mobile", Description = "Latest model smartphone" },
            new Product { Id = 3, Name = "Keyboard", Description = "Mechanical gaming keyboard" }
        };

        public IEnumerable<Product> GetAllProducts()
        {
            return _products;
        }

    }
}