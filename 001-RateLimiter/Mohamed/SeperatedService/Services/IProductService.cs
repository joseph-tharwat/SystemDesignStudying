using SeperatedService.Entities;

namespace SeperatedService.Services
{
    public interface IProductService
    {
        public IEnumerable<Product> GetAllProducts();
    }
}
