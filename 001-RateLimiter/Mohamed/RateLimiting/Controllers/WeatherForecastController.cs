using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace RateLimiting.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {

        [EnableRateLimiting("RateLimiting")]
        [HttpPost("login")]
        public IActionResult Login()
        {          
            Thread.Sleep(1000); // Simulate some processing time
            return Ok("Login successful");
        }
    }
}
