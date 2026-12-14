

using Microsoft.AspNetCore.Mvc;

namespace RateLimeter.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class HelloController : ControllerBase
    {
        public ActionResult<string> Hello()
        {
            return "Hello world \n";
        }
    }
}
