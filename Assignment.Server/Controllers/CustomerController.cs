using Assignment.Server.DTOs.Customer;
using Assignment.Server.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Assignment.Server.Controllers
{
    [ApiController]
    [Route("api/v1/customers")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerIngestionService _service;

        public CustomerController(
            ICustomerIngestionService service)
        {
            _service = service;
        }

        [HttpPost("ingest")]
        public async Task<IActionResult> Ingest(
            CustomerRequestDto request)
        {
            var result = await _service.IngestAsync(request);

            return StatusCode(result.StatusCode, result.Response);
        }
    }
}
