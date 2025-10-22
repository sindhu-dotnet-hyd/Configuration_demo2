using Configuration_demo2.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Configuration_demo2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfigController : ControllerBase
    {
        private readonly AppSettings _settings;

        public ConfigController(IOptions<AppSettings> options)
        {
            _settings = options.Value;
        }

        [HttpGet("settings")]
        public IActionResult GetSettings()
        {
            return Ok(_settings);
        }
    }
}
