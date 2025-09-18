using System.Text.Json.Serialization;

namespace ODataRecovery.Dtos
{
    public class CountryStats
    {
        [JsonPropertyName("country")]
        public string Country { get; set; }

        [JsonPropertyName("totalRecovery")]
        public long TotalRecovered { get; set; }
    }
}
