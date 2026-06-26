using Assignment.Server.Entities;

namespace Assignment.Server.Repositories.Interfaces
{
    public interface IItemRepository
    {
        // Staging Log
        Task SaveItemLogAsync(ItemLogEntity itemLog);

        Task<ItemLogEntity?> GetItemLogAsync(Guid logId);

        Task<IEnumerable<ItemLogEntity>> GetPendingItemLogsAsync();

        Task UpdateProcessStatusAsync(
            Guid logId,
            string processStatus,
            string? processError);

        // Item
        Task UpsertItemAsync(ItemEntity item);

        Task SaveItemUomConversionAsync(
            ItemUomConversionEntity conversion);
    }
}
