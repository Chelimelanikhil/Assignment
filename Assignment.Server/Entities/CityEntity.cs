namespace Assignment.Server.Entities
{
    public class CityEntity
    {
        public int CityId { get; set; }

        public string CityCode { get; set; } = string.Empty;

        public string CityName { get; set; } = string.Empty;

        public int RegionId { get; set; }
    }
}
