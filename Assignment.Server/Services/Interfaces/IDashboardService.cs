using Assignment.Server.DTOs.Dashboard;

namespace Assignment.Server.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardSummaryDto> GetSummaryAsync();

        Task<IEnumerable<DashboardLogDto>> GetCustomerLogsAsync();

        Task<IEnumerable<DashboardLogDto>> GetItemLogsAsync();

        Task<DashboardDetailDto?> GetLogDetailsAsync(Guid referenceId);
    }
}