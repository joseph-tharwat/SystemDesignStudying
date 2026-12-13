using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Distributed;

namespace SimpleSerive.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class ProductController(IConfiguration config, IDistributedCache cache) : ControllerBase
    {

        [HttpGet("{id:int}")]
        public async Task<ActionResult<string>> Get(int id)
        {
            //get from cache
            var key = $"product:price:{id}";
            var cachedResult = await cache.GetStringAsync(key);
            if (cachedResult is not null)
            {
                return Ok("replica id="+Environment.MachineName.ToString() + " cached value=" + cachedResult);
            }

            try
            {
                //else query DB.... 
                await Task.Delay(2000); //simulate the delay of the DB
                await using var con = new SqlConnection(config.GetConnectionString("DB"));
                await con.OpenAsync();
                await using var cmd = new SqlCommand("SELECT Price FROM Products WHERE Id = @id", con);
                cmd.Parameters.AddWithValue("@id", id);
                var result = await cmd.ExecuteScalarAsync();

                var price = Convert.ToDecimal(result).ToString();
                await cache.SetStringAsync(key, price, new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(15)
                });
                return Ok("replica id="+Environment.MachineName.ToString()  + " DB value=" + Convert.ToDecimal(result).ToString());
            }
            catch (Exception ex)
            {
                return BadRequest("error database: " + ex.Message);
            }

        }
    }
}
