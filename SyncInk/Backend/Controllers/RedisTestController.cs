using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;
using System.IdentityModel.Tokens.Jwt;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/redis-test")]
    public class RedisTestController : ControllerBase
    {
        private readonly IConnectionMultiplexer _redis;

        public RedisTestController()
        {
            // same Redis instance as SignalR uses
            _redis = ConnectionMultiplexer.Connect("localhost:6379");
        }

        [HttpGet("set-get")]
        public async Task<IActionResult> SetAndGet()
        {
            Console.WriteLine("🔥 Redis test endpoint HIT");

            var redis = ConnectionMultiplexer.Connect("localhost:6379");
            var db = redis.GetDatabase();

            await db.StringSetAsync("test:key", "Hello from backend");
            var value = await db.StringGetAsync("test:key");

            Console.WriteLine("🔥 Value from Redis: " + value);

            return Ok(new
            {
                redisValue = value.ToString()
            });
        }


        [Authorize]
        [HttpGet("username")]
        public IActionResult Username()
        {
            var jwtCookie = Request.Cookies["auth_token"];
            if (string.IsNullOrEmpty(jwtCookie))
            {
                return Unauthorized("Cookie not found");
            }
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(jwtCookie) as JwtSecurityToken;
            var uniqueName = jsonToken?.Claims.FirstOrDefault(c => c.Type == "unique_name")?.Value;
            if (string.IsNullOrEmpty(uniqueName))
            {
                return BadRequest("UniqueName claim not found in token");
            }
            return Ok(new
            {
                Username = uniqueName
            });
        }

    }
}
