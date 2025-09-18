using System.Text.Json.Serialization;

namespace ODataDeath.Dtos
{
    public class CountryStats
    {
        [JsonPropertyName("country")]
        public string Country { get; set; }

        [JsonPropertyName("totalDeaths")]
        public long TotalDeaths { get; set; }
    }
}
