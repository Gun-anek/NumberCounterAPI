using System.Threading;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("api/view")]
    public class ViewController : ControllerBase
    {
        private static int num;

        [HttpPost("counter")]
        public IActionResult AddCounter()
        {
            var value = Interlocked.Increment(ref num);
            return Ok(value);
        }

        [HttpGet("counter")]
        public IActionResult GetCounter()
        {
            return Ok(Volatile.Read(ref num));
        }

        [HttpDelete("counter")]
        public IActionResult DeleteCounter()
        {
            Interlocked.Exchange(ref num, 0);
            return Ok(0);
        }
    }
}
