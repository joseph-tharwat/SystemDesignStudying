

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace RateLimeter.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class HelloController : ControllerBase
    {
        [HttpGet(Name = "HelloTokenBucket")]
        [EnableRateLimiting("TokenBucket")]
        public ActionResult<string> TokenBucket()
        {
            return "Hello TokenBucket rate limiter";
        }

        [HttpGet(Name = "HelloConcurrency")]
        [EnableRateLimiting("Concurrency")]
        public ActionResult<string> HelloConcurrency()
        {
            return "Hello Concurrency rate limiter";
        }

        [HttpGet(Name = "HelloLeakingBucket")]
        [EnableRateLimiting("LeakingBucket")]
        public ActionResult<string> HelloLeakingBucket()
        {
            return "Hello LeakingBucket rate limiter";
        }


        [HttpGet(Name = "HelloSlidingWindow")]
        [EnableRateLimiting("SlidingWindow")]
        public ActionResult<string> HelloSlidingWindow()
        {
            return "Hello SlidingWindow rate limiter";
        }

        [HttpGet(Name = "Hello")]
        public ActionResult<string> Hello()
        {
            return "Hello world No rate limiter";
        }
    }
}
