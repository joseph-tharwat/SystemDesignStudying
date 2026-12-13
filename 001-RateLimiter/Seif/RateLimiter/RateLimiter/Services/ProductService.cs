using RateLimiter.Entities;
using System.Collections.Concurrent;

namespace RateLimiter.Services
{
    public class ProductService
    {
        //private readonly Dictionary<int, Product> _products = new();
        private readonly List<Product> _products = new();
        private int _nextId = 0;
        public ProductService()
        {
            _products.Add(new Product { Id = ++_nextId, Name = "Product 1", Price = 10.99m });
            _products.Add(new Product { Id = ++_nextId, Name = "Product 2", Price = 19.99m });
        }

        public IEnumerable<Product> GetAll() => _products.ToList();
        public Product? GetById (int id) => _products.FirstOrDefault(p => p.Id == id);


    }
}
