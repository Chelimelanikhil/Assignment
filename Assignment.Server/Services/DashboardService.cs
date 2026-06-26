using Assignment.Server.DTOs.Dashboard;
using Assignment.Server.Repositories.Interfaces;
using Assignment.Server.Services.Interfaces;

namespace Assignment.Server.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _repository;

        public DashboardService(IDashboardRepository repository)
        {
            _repository = repository;
        }

        public Task<DashboardSummaryDto> GetSummaryAsync()
            => _repository.GetSummaryAsync();

        public Task<IEnumerable<DashboardLogDto>> GetCustomerLogsAsync()
            => _repository.GetCustomerLogsAsync();

        public Task<IEnumerable<DashboardLogDto>> GetItemLogsAsync()
            => _repository.GetItemLogsAsync();

        public Task<DashboardDetailDto?> GetLogDetailsAsync(Guid referenceId)
            => _repository.GetLogDetailsAsync(referenceId);
    }
}