using Assignment.Server.Entities;

namespace Assignment.Server.Repositories.Interfaces
{
    public interface IItemRepository
    {
        Task SaveItemLogAsync(ItemLogEntity itemLog);

        Task<IEnumerable<ItemLogEntity>> GetPendingItemLogsAsync();

        Task UpdateProcessStatusAsync(
            Guid logId,
            string processStatus,
            string? processError);

        Task<int> UpsertItemAsync(ItemEntity item);

        Task SaveItemUomConversionAsync(
            int itemId,
            int uomId,
            decimal conversionFactor);
    }
}