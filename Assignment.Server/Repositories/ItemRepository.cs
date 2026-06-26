using Assignment.Server.Entities;
using Assignment.Server.Repositories.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Assignment.Server.Repositories
{
    public class ItemRepository : IItemRepository
    {
        private readonly IConfiguration _configuration;

        public ItemRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));
        }

        #region Item Log

        public async Task SaveItemLogAsync(ItemLogEntity itemLog)
        {
            const string sql = @"
INSERT INTO log_item_ingestion
(
    log_id,
    request_time,
    raw_payload,
    http_status,
    status,
    validation_details,
    process_status,
    process_error
)
VALUES
(
    @LogId,
    @RequestTime,
    @RawPayload,
    @HttpStatus,
    @Status,
    @ValidationDetails,
    @ProcessStatus,
    @ProcessError
);";

            using var connection = CreateConnection();

            await connection.ExecuteAsync(sql, itemLog);
        }

        public async Task<IEnumerable<ItemLogEntity>> GetPendingItemLogsAsync()
        {
            const string sql = @"
SELECT *
FROM log_item_ingestion
WHERE status='SUCCESS'
AND process_status='PENDING'
ORDER BY request_time";

            using var connection = CreateConnection();

            return await connection.QueryAsync<ItemLogEntity>(sql);
        }

        public async Task UpdateProcessStatusAsync(
            Guid logId,
            string processStatus,
            string? processError)
        {
            const string sql = @"
UPDATE log_item_ingestion
SET
    process_status=@ProcessStatus,
    process_error=@ProcessError
WHERE log_id=@LogId";

            using var connection = CreateConnection();

            await connection.ExecuteAsync(sql, new
            {
                LogId = logId,
                ProcessStatus = processStatus,
                ProcessError = processError
            });
        }

        #endregion

        #region Item

        public async Task<int> UpsertItemAsync(ItemEntity item)
        {
            using var connection = CreateConnection();

            return await connection.QuerySingleAsync<int>(
                "usp_UpsertItem",
                new
                {
                    item.ItemCode,
                    item.ItemName,
                    item.SalesOrgCode,
                    item.BaseUomId,
                    item.BrandId,
                    item.CategoryId,
                    item.IsBatchEnabled,
                    item.IsActive
                },
                commandType: CommandType.StoredProcedure);
        }

        public async Task SaveItemUomConversionAsync(
            int itemId,
            int uomId,
            decimal conversionFactor)
        {
            using var connection = CreateConnection();

            await connection.ExecuteAsync(
                "usp_SaveItemUomConversion",
                new
                {
                    ItemId = itemId,
                    UomId = uomId,
                    ConversionFactor = conversionFactor
                },
                commandType: CommandType.StoredProcedure);
        }

        #endregion
    }
}