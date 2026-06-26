using Assignment.Server.DTOs.Item;

namespace Assignment.Server.Services.Interfaces
{
    public interface IItemIngestionService
    {
        Task<(bool Success, object Response, int StatusCode)> IngestAsync(
            ItemRequestDto request);
    }
}
