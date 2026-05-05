using Microsoft.AspNetCore.Mvc;
using SmartERP.Services;
using SmartERP.AuthDTOs;
using Microsoft.AspNetCore.Authorization;

namespace SmartERP.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _auth;

        public AuthController(AuthService auth)
        {
            _auth = auth;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDTO dto)
        {
            var result = await _auth.Register(dto);
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            var token = await _auth.Login(dto);
            if (token == null) return Unauthorized();
            return Ok(token);
        }
    }
}