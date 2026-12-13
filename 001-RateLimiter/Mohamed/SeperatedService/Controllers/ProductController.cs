using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SeperatedService.Services;

namespace SeperatedService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public IActionResult GetAllProduct()
        {
            var products = _productService.GetAllProducts();
            return Ok(products);
        }

    }
}
