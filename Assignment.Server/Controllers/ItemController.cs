using Assignment.Server.DTOs.Item;
using Assignment.Server.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Assignment.Server.Controllers
{
    [ApiController]
    [Route("api/v1/items")]
    public class ItemController : ControllerBase
    {
        private readonly IItemIngestionService _itemIngestionService;

        public ItemController(IItemIngestionService itemIngestionService)
        {
            _itemIngestionService = itemIngestionService;
        }

        [HttpPost("ingest")]
        public async Task<IActionResult> Ingest(
            [FromBody] ItemRequestDto request)
        {
            var result = await _itemIngestionService.IngestAsync(request);

            return StatusCode(result.StatusCode, result.Response);
        }
    }
}