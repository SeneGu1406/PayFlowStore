
using Microsoft.AspNetCore.Mvc;

namespace PayFlowStore.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                status = "Online",
                application = "PayFlow Store",
                message = "API funcionando com sucesso!"
            });
        }
    }
}
