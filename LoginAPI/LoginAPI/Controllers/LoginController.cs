using Microsoft.AspNetCore.Mvc;
using LoginAPI.DTOs;
using LoginAPI.Services;

namespace LoginAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly ILoginService _loginService;

        public LoginController(ILoginService loginService)
        {
            _loginService = loginService;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequest)
        {
            var result = await _loginService.LoginAsync(loginRequest);

            if (result == null)
                return Unauthorized("Login failed");

            return Ok(result);
        }
    }
}