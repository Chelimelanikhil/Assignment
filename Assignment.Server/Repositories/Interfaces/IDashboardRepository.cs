using Assignment.Server.DTOs.Dashboard;

namespace Assignment.Server.Repositories.Interfaces
{
    public interface IDashboardRepository
    {
        Task<DashboardSummaryDto> GetSummaryAsync();

        Task<IEnumerable<DashboardLogDto>> GetCustomerLogsAsync();

        Task<IEnumerable<DashboardLogDto>> GetItemLogsAsync();

        Task<DashboardDetailDto?> GetLogDetailsAsync(Guid referenceId);
    }
}