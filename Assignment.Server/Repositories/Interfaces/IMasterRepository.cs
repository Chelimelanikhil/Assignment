namespace Assignment.Server.Repositories.Interfaces
{
    public interface IMasterRepository
    {
        // Customer Masters

        Task<int> UpsertRegionAsync(
            string regionCode,
            string regionName);

        Task<int> UpsertCityAsync(
            string cityCode,
            string cityName,
            int regionId);

        Task<int> UpsertPaymentTermAsync(
            string paymentTermCode,
            string paymentTermName,
            int creditDays);

        Task<int> UpsertChannelAsync(
            string channelCode,
            string channelName);

        // Item Masters

        Task<int> UpsertBrandAsync(
            string brandCode,
            string brandName);

        Task<int> UpsertCategoryAsync(
            string categoryCode,
            string categoryName);

        Task<int> UpsertUomAsync(
            string uomCode);
    }
}
