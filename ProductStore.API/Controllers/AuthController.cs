using Microsoft.AspNetCore.Mvc;
using ProductStore.Application.DTOs;
using ProductStore.Application.Interfaces;

namespace ProductStore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public IActionResult Register(UserDto request)
        {
            var user = _authService.Register(request);
            return Ok(user);
        }

        [HttpPost("login")]
        public IActionResult Login(UserDto request)
        {
            var token = _authService.Login(request);
            if (token == null)
            {
                return BadRequest("Wrong username or password.");
            }
            return Ok(new { token }); // Return JSON object
        }
    }
}