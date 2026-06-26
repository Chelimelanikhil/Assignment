using Assignment.Server.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Assignment.Server.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(
            IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("summary")]
        public async Task<IActionResult> Summary()
        {
            return Ok(await _dashboardService.GetSummaryAsync());
        }

        [HttpGet("customers")]
        public async Task<IActionResult> Customers()
        {
            return Ok(await _dashboardService.GetCustomerLogsAsync());
        }

        [HttpGet("items")]
        public async Task<IActionResult> Items()
        {
            return Ok(await _dashboardService.GetItemLogsAsync());
        }

        [HttpGet("details/{referenceId}")]
        public async Task<IActionResult> Details(Guid referenceId)
        {
            var result = await _dashboardService.GetLogDetailsAsync(referenceId);

            if (result == null)
                return NotFound();

            return Ok(result);
        }
    }
}