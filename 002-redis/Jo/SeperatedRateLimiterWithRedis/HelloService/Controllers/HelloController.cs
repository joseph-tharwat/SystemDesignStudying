

using Microsoft.AspNetCore.Mvc;

namespace RateLimeter.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class HelloController : ControllerBase
    {
        [HttpGet(Name = "HelloTokenBucket")]
        public ActionResult<string> TokenBucket()
        {
            return "Hello TokenBucket rate limiter";
        }

        [HttpGet(Name = "HelloConcurrency")]
        public ActionResult<string> HelloConcurrency()
        {
            return "Hello Concurrency rate limiter";
        }

        [HttpGet(Name = "HelloLeakingBucket")]
        public ActionResult<string> HelloLeakingBucket()
        {
            return "Hello LeakingBucket rate limiter";
        }


        [HttpGet(Name = "HelloSlidingWindow")]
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
