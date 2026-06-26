using Assignment.Server.Repositories.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Assignment.Server.Repositories
{
    public class MasterRepository : IMasterRepository
    {
        private readonly IConfiguration _configuration;

        public MasterRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));
        }

        #region Customer Masters

        public async Task<int> UpsertRegionAsync(
            string regionCode,
            string regionName)
        {
            using var connection = CreateConnection();

            return await connection.QuerySingleAsync<int>(
                "usp_UpsertRegion",
                new
                {
                    RegionCode = regionCode,
                    RegionName = regionName
                },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpsertCityAsync(
            string cityCode,
            string cityName,
            int regionId)
        {
            using var connection = CreateConnection();

            return await connection.QuerySingleAsync<int>(
                "usp_UpsertCity",
                new
                {
                    CityCode = cityCode,
                    CityName = cityName,
                    RegionId = regionId
                },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpsertPaymentTermAsync(
            string paymentTermCode,
            string paymentTermName,
            int creditDays)
        {
            using var connection = CreateConnection();

            return await connection.QuerySingleAsync<int>(
                "usp_UpsertPaymentTerm",
                new
                {
                    PaymentTermCode = paymentTermCode,
                    PaymentTermName = paymentTermName,
                    CreditDays = creditDays
                },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpsertChannelAsync(
            string channelCode,
            string channelName)
        {
            using var connection = CreateConnection();

            return await connection.QuerySingleAsync<int>(
                "usp_UpsertChannel",
                new
                {
                    ChannelCode = channelCode,
                    ChannelName = channelName
                },
                commandType: CommandType.StoredProcedure);
        }

        #endregion

        #region Item Masters

        public async Task<int> UpsertBrandAsync(
            string brandCode,
            string brandName)
        {
            using var connection = CreateConnection();

            return await connection.QuerySingleAsync<int>(
                "usp_UpsertBrand",
                new
                {
                    BrandCode = brandCode,
                    BrandName = brandName
                },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpsertCategoryAsync(
            string categoryCode,
            string categoryName)
        {
            using var connection = CreateConnection();

            return await connection.QuerySingleAsync<int>(
                "usp_UpsertCategory",
                new
                {
                    CategoryCode = categoryCode,
                    CategoryName = categoryName
                },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpsertUomAsync(
            string uomCode)
        {
            using var connection = CreateConnection();

            return await connection.QuerySingleAsync<int>(
                "usp_UpsertUom",
                new
                {
                    UomCode = uomCode
                },
                commandType: CommandType.StoredProcedure);
        }

        #endregion
    }
}