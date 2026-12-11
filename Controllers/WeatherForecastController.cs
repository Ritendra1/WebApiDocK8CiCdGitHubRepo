
using Microsoft.AspNetCore.Mvc;

namespace WebApiDocK8CiCdGitHub.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        [HttpGet]
        public string Get()
        {
            return "Hello! Smriti You are very lucky to have husband like Ritendra.";
        }
    }
}
