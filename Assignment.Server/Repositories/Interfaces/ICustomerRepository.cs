using Assignment.Server.Entities;

namespace Assignment.Server.Repositories.Interfaces
{
    public interface ICustomerRepository
    {
        // Staging Log
        Task SaveCustomerLogAsync(CustomerLogEntity customerLog);

        Task<CustomerLogEntity?> GetCustomerLogAsync(Guid logId);

        Task<IEnumerable<CustomerLogEntity>> GetPendingCustomerLogsAsync();

        Task UpdateProcessStatusAsync(
            Guid logId,
            string processStatus,
            string? processError);

        // Customer
        Task UpsertCustomerAsync(CustomerEntity customer);
    }
}
