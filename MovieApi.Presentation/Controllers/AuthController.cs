using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MovieApi.Contracts.Contracts;
using MovieApi.Core.DTOs;
using MovieApi.Core.Exceptions;

namespace MovieApi.Presentation.Controllers
{
    [Route("api/auth/login")]
    [ApiController]
    [ApiVersion("1.0")]
    public class AuthController(IServiceManager serviceManager, ILogger<AuthController> logger) : ControllerBase
    {
        private readonly IServiceManager _serviceManager = serviceManager;
        private readonly ILogger _logger = logger;

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            try
            {
                var token = await _serviceManager.AuthService.Login(loginDto);
                if (token == null)
                {
                    return Unauthorized();
                }

                return Ok(new { token });

            }
            catch (RuleException ex)
            {

                return Unauthorized(ex.Message);
            }

        }
    }
}