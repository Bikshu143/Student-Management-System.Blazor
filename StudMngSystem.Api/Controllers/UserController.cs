using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudMngSystem.Api.Data;

namespace StudMngSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(AppDbContext appContext) : ControllerBase
    {
        private readonly AppDbContext appDbContext=appContext;

        [HttpPost("login")]
        public async Task<ActionResult<User>> Login([FromBody] User user)
        {
            var data = await appDbContext.User
                .FirstOrDefaultAsync(c => c.Username == user.Username && c.Password == user.Password);

            if (data == null)
            {
                return Unauthorized(new { message = "Invalid username or password" });
            }

            return Ok(data);
        }

    }
}
