using Checkpoint4_97760_98160.Model;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using Newtonsoft.Json;
using StackExchange.Redis;
using System.Security.Cryptography.X509Certificates;

namespace Checkpoint4_97760_98160.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        private static ConnectionMultiplexer redis;

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            string key = "get-users";

            redis =  ConnectionMultiplexer.Connect("localhost:6379");
            IDatabase db = redis.GetDatabase();
            await db.KeyExpireAsync(key, TimeSpan.FromMinutes(15));
            string userValue = await db.StringGetAsync(key);

            if(!string.IsNullOrEmpty(userValue))
            {
                return Ok(userValue);
            }

            using var connection = new MySqlConnection("Server=localhost;Database=fiap;User=root;Password=123;");
            await connection.OpenAsync();
            string query = "SELECT id, name, email, ultimoacesso FROM users";
            var users = await connection.QueryAsync<Users>(query);
            string usersJson = JsonConvert.SerializeObject(users);
            await db.StringSetAsync(key, usersJson);

            return Ok(users);
        }
    }
}
