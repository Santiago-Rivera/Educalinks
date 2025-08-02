using Microsoft.AspNetCore.Mvc;
using Educalinks.DTOs;
using Educalinks.Services;
namespace Educalinks.Controllers
{
    [ApiController]
    [Route("api/portafolio")]
    public class PortafolioController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var portafolio = new PortafolioServices();
            return Ok(portafolio.GetPortafolio());
        }
    }
}
