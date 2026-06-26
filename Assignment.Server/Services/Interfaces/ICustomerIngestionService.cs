using Assignment.Server.DTOs.Customer;

namespace Assignment.Server.Services.Interfaces
{
    public interface ICustomerIngestionService
    {
        Task<(bool Success, object Response, int StatusCode)> IngestAsync(CustomerRequestDto request);
    }
}
