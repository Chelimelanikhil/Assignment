using Assignment.Server.DTOs.Dashboard;
using Assignment.Server.Repositories.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Assignment.Server.Repositories
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly IConfiguration _configuration;

        public DashboardRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));
        }

        public async Task<DashboardSummaryDto> GetSummaryAsync()
        {
            const string sql = @"

SELECT

-- Overall Counts

(
    SELECT COUNT(*) FROM log_customer_ingestion
) +
(
    SELECT COUNT(*) FROM log_item_ingestion
) AS TotalRequests,

(
    SELECT COUNT(*) FROM log_customer_ingestion
) AS CustomerRequests,

(
    SELECT COUNT(*) FROM log_item_ingestion
) AS ItemRequests,

-- Overall API Status

(
    SELECT COUNT(*) FROM log_customer_ingestion
    WHERE http_status = 202
) +
(
    SELECT COUNT(*) FROM log_item_ingestion
    WHERE http_status = 202
) AS ApiSuccess,

(
    SELECT COUNT(*) FROM log_customer_ingestion
    WHERE http_status = 400
) +
(
    SELECT COUNT(*) FROM log_item_ingestion
    WHERE http_status = 400
) AS ApiFailure,

-- Overall Processing Status

(
    SELECT COUNT(*) FROM log_customer_ingestion
    WHERE process_status = 'PENDING'
) +
(
    SELECT COUNT(*) FROM log_item_ingestion
    WHERE process_status = 'PENDING'
) AS Pending,

(
    SELECT COUNT(*) FROM log_customer_ingestion
    WHERE process_status = 'PROCESSED'
) +
(
    SELECT COUNT(*) FROM log_item_ingestion
    WHERE process_status = 'PROCESSED'
) AS Processed,

(
    SELECT COUNT(*) FROM log_customer_ingestion
    WHERE process_status = 'ERROR'
) +
(
    SELECT COUNT(*) FROM log_item_ingestion
    WHERE process_status = 'ERROR'
) AS Error,

-- Customer Domain

(
    SELECT COUNT(*)
    FROM log_customer_ingestion
    WHERE http_status = 202
) AS CustomerApiSuccess,

(
    SELECT COUNT(*)
    FROM log_customer_ingestion
    WHERE process_status = 'PROCESSED'
) AS CustomerProcessed,

-- Item Domain

(
    SELECT COUNT(*)
    FROM log_item_ingestion
    WHERE http_status = 202
) AS ItemApiSuccess,

(
    SELECT COUNT(*)
    FROM log_item_ingestion
    WHERE process_status = 'PROCESSED'
) AS ItemProcessed;
";

            using var connection = CreateConnection();

            return await connection.QuerySingleAsync<DashboardSummaryDto>(sql);
        }

        public async Task<IEnumerable<DashboardLogDto>> GetCustomerLogsAsync()
        {
            const string sql = @"

SELECT

log_id AS ReferenceId,
'Customer' AS Domain,
request_time AS RequestTime,
http_status AS HttpStatus,
validation_details AS ValidationDetails,
process_status AS ProcessStatus

FROM log_customer_ingestion

ORDER BY request_time DESC";

            using var connection = CreateConnection();

            return await connection.QueryAsync<DashboardLogDto>(sql);
        }

        public async Task<IEnumerable<DashboardLogDto>> GetItemLogsAsync()
        {
            const string sql = @"

SELECT

log_id AS ReferenceId,
'Item' AS Domain,
request_time AS RequestTime,
http_status AS HttpStatus,
validation_details AS ValidationDetails,
process_status AS ProcessStatus

FROM log_item_ingestion

ORDER BY request_time DESC";

            using var connection = CreateConnection();

            return await connection.QueryAsync<DashboardLogDto>(sql);
        }

        public async Task<DashboardDetailDto?> GetLogDetailsAsync(Guid referenceId)
        {
            const string sql = @"

SELECT TOP 1

log_id AS ReferenceId,
'Customer' AS Domain,
raw_payload AS RawPayload,
validation_details AS ValidationDetails,
process_error AS ProcessError,
process_status AS ProcessStatus

FROM log_customer_ingestion
WHERE log_id=@ReferenceId

UNION ALL

SELECT TOP 1

log_id,
'Item',
raw_payload,
validation_details,
process_error,
process_status

FROM log_item_ingestion
WHERE log_id=@ReferenceId";

            using var connection = CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<DashboardDetailDto>(
                sql,
                new { ReferenceId = referenceId });
        }
    }
}