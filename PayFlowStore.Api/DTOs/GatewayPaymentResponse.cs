
using System.Text.Json.Serialization;

namespace PayFlowStore.Api.DTOs
{
    public class GatewayPaymentResponse
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("environment")]
        public string Environment { get; set; } = string.Empty;

        [JsonPropertyName("simulated")]
        public bool Simulated { get; set; }

        [JsonPropertyName("pix_code")]
        public string? PixCode { get; set; }
    }
}
