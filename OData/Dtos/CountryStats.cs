using System.Text.Json.Serialization;

namespace OData.Dtos
{
    public class CountryStats
    {
        [JsonPropertyName("country")]
        public string Country { get; set; }

        [JsonPropertyName("totalConfirmed")]
        public long TotalConfirmed { get; set; }
    }
}
