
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
            return "Hello! My new version is deployed using GitHub Actions CI/CD and Kubernetes.";
        }
    }
}
