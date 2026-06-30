using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MovieApi.Contracts.Contracts;

namespace MovieApi.Presentation.Controllers
{
    [Route("/api/securedata")]
    [ApiController]
    [Authorize]
    public class SecureDataController(IServiceManager serviceManager, ILogger<SecureDataController> logger) : ControllerBase
    {
        private readonly IServiceManager _serviceManager = serviceManager;
        private readonly ILogger<SecureDataController> _logger = logger;

        [HttpGet]
        public IActionResult GetSecureData()
        {
            var userName = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;

            return Ok(new {Message =$"Grattis {userName}, du har nått en skyddad endpoint!"});
        }

    }
}