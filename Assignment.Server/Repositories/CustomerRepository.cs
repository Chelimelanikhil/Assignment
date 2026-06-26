using Assignment.Server.Entities;
using Assignment.Server.Repositories.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Assignment.Server.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly IConfiguration _configuration;

        public CustomerRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));
        }

        #region Staging Log

        public async Task SaveCustomerLogAsync(CustomerLogEntity customerLog)
        {
            const string sql = @"
INSERT INTO log_customer_ingestion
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

            await connection.ExecuteAsync(sql, customerLog);
        }

        public async Task<CustomerLogEntity?> GetCustomerLogAsync(Guid logId)
        {
            const string sql = @"
SELECT *
FROM log_customer_ingestion
WHERE log_id = @LogId";

            using var connection = CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<CustomerLogEntity>(
                sql,
                new { LogId = logId });
        }

        public async Task<IEnumerable<CustomerLogEntity>> GetPendingCustomerLogsAsync()
        {
            const string sql = @"
SELECT *
FROM log_customer_ingestion
WHERE status = 'SUCCESS'
AND process_status = 'PENDING'
ORDER BY request_time";

            using var connection = CreateConnection();

            return await connection.QueryAsync<CustomerLogEntity>(sql);
        }

        public async Task UpdateProcessStatusAsync(
            Guid logId,
            string processStatus,
            string? processError)
        {
            const string sql = @"
UPDATE log_customer_ingestion
SET
    process_status = @ProcessStatus,
    process_error = @ProcessError
WHERE log_id = @LogId";

            using var connection = CreateConnection();

            await connection.ExecuteAsync(sql, new
            {
                LogId = logId,
                ProcessStatus = processStatus,
                ProcessError = processError
            });
        }

        #endregion

        #region Customer

        public async Task UpsertCustomerAsync(CustomerEntity customer)
        {
            const string sql = @"

IF EXISTS
(
    SELECT 1
    FROM T_CUSTOMER
    WHERE customer_code = @CustomerCode
)
BEGIN

    UPDATE T_CUSTOMER
    SET

        customer_name = @CustomerName,
        contact_no = @ContactNo,
        email = @Email,
        city_id = @CityId,
        payment_term_id = @PaymentTermId,
        channel_id = @ChannelId,
        customer_type = @CustomerType,
        credit_limit = @CreditLimit,
        is_active = @IsActive,
        is_blocked = @IsBlocked,

        modified_on = GETUTCDATE()

    WHERE customer_code = @CustomerCode

END
ELSE
BEGIN

    INSERT INTO T_CUSTOMER
    (
        customer_code,
        customer_name,
        contact_no,
        email,
        city_id,
        payment_term_id,
        channel_id,
        customer_type,
        credit_limit,
        is_active,
        is_blocked,
        created_on
    )
    VALUES
    (
        @CustomerCode,
        @CustomerName,
        @ContactNo,
        @Email,
        @CityId,
        @PaymentTermId,
        @ChannelId,
        @CustomerType,
        @CreditLimit,
        @IsActive,
        @IsBlocked,
        GETUTCDATE()
    )

END";

            using var connection = CreateConnection();

            await connection.ExecuteAsync(sql, customer);
        }

        #endregion
    }
}