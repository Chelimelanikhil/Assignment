using System.Text.Json;
using Assignment.Server.DTOs.Common;
using Assignment.Server.DTOs.Item;
using Assignment.Server.Entities;
using Assignment.Server.Repositories.Interfaces;
using Assignment.Server.Services.Interfaces;

namespace Assignment.Server.Services
{
    public class ItemProcessorService : IItemProcessorService
    {
        private readonly IItemRepository _itemRepository;
        private readonly IMasterRepository _masterRepository;

        public ItemProcessorService(
            IItemRepository itemRepository,
            IMasterRepository masterRepository)
        {
            _itemRepository = itemRepository;
            _masterRepository = masterRepository;
        }

        public async Task ProcessPendingItemsAsync()
        {
            var logs = await _itemRepository.GetPendingItemLogsAsync();

            foreach (var log in logs)
            {
                try
                {
                    Console.WriteLine($"Processing Item Log : {log.LogId}");

                    var request = JsonSerializer.Deserialize<ItemRequestDto>(
                        log.RawPayload);

                    if (request == null || request.Material == null)
                        continue;

                    var material = request.Material;

                    // Upsert Brand
                    var brandId = await _masterRepository.UpsertBrandAsync(
                        material.BrandCode,
                        material.BrandName);

                    // Upsert Category
                    var categoryId = await _masterRepository.UpsertCategoryAsync(
                        material.CategoryCode,
                        material.CategoryName);

                    // Upsert Base UOM
                    var baseUomId = await _masterRepository.UpsertUomAsync(
                        material.BaseUOM);

                    // Save Item
                    var itemId = await _itemRepository.UpsertItemAsync(
                        new ItemEntity
                        {
                            ItemCode = material.ItemCode,
                            ItemName = material.ItemName,
                            SalesOrgCode = material.SalesOrgCode,
                            BaseUomId = baseUomId,
                            BrandId = brandId,
                            CategoryId = categoryId,
                            IsBatchEnabled = material.IsBatchEnabled,
                            IsActive = material.IsActive == "1"
                        });

                    // Save UOM Conversions
                    foreach (var uom in material.UomList)
                    {
                        var uomId = await _masterRepository.UpsertUomAsync(
                            uom.Uom);

                        await _itemRepository.SaveItemUomConversionAsync(
                            itemId,
                            uomId,
                            uom.ConversionFactor);
                    }

                    await _itemRepository.UpdateProcessStatusAsync(
                        log.LogId,
                        ProcessStatus.Processed,
                        null);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);

                    await _itemRepository.UpdateProcessStatusAsync(
                        log.LogId,
                        ProcessStatus.Error,
                        ex.ToString());
                }
            }
        }
    }
}