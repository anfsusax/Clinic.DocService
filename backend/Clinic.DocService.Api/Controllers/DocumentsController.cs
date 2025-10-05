using Clinic.DocService.Api.Models;
using Clinic.DocService.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.DocService.Api.Controllers
{ 
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentsController : ControllerBase
    {
        private readonly DocumentGenerator _documentGenerator;

        public DocumentsController()
        {
            _documentGenerator = new DocumentGenerator();
        }

        [HttpPost("generate")]
        public IActionResult Generate([FromBody] DocumentRequest request)
        {
            try
            {
                var result = _documentGenerator.Generate(request);
                return Ok(new { success = true, message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, error = ex.Message });
            }
        }
    }
}
