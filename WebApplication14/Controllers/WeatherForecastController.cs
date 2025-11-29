using Microsoft.AspNetCore.Mvc;
using WebApplication14.Hub;

namespace WebApplication14.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto model, [FromServices] TokenService tokenService)
        {
            // Example: normally you'd validate with DB/Identity
            if (model.Email == "test1@test.com" && model.Password == "123456")
            {
                string token = tokenService.CreateToken("2", model.Email);

                return Ok(new
                {
                    token = token,
                    message = "Login successful"
                });
            }
            if (model.Email == "test@test.com" && model.Password == "123456")
            {
                string token = tokenService.CreateToken("1", model.Email);

                return Ok(new
                {
                    token = token,
                    message = "Login successful"
                });
            }

            return Unauthorized(new { message = "Invalid email or password" });
        }
    }
}