using CineSpot.Models.Entities;
using CineSpot.Services;
using Microsoft.AspNetCore.Mvc;

namespace CineSpot.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User user, string password)
        {
            var result = await _authService.RegisterAsync(user, password);
            if (!result.Succeeded) return BadRequest(result.Errors);
            return Ok(user);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(string username, string password)
        {
            var result = await _authService.LoginAsync(username, password);
            if (!result.Succeeded) return Unauthorized();
            return Ok(new { Username = username });
        }
    }
}
