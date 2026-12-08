

using Microsoft.AspNetCore.Mvc;

namespace RateLimeter.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HelloController : ControllerBase
    {
        [HttpGet(Name = "Hello")]
        public ActionResult<string> Get()
        {
            return "Hello world";
        }
    }
}
