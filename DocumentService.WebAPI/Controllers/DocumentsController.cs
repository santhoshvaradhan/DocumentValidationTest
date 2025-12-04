using DocumentService.WebAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace DocumentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentsController : ControllerBase
    {
        [HttpPost]
        public IActionResult CreateDocument([FromBody] Document document)
        {
            return Ok();
        }
    }
}