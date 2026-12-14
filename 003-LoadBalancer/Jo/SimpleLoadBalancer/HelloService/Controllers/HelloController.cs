

using Microsoft.AspNetCore.Mvc;

namespace RateLimeter.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class HelloController : ControllerBase
    {
        public async Task<ActionResult<string>> Hello()
        {
            return Environment.MachineName.ToString() + " Hello world \n";
        }
    }
}
