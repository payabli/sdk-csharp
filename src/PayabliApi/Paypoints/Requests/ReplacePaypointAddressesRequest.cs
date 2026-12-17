using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[Serializable]
public record ReplacePaypointAddressesRequest
{
    /// <summary>
    /// From 0 to 5 addresses, with at most one of each type. This set
    /// replaces all of the location's own addresses. Send an empty array to
    /// remove them all.
    /// </summary>
    [JsonPropertyName("addresses")]
    public IEnumerable<PaypointAddressRequest> Addresses { get; set; } =
        new List<PaypointAddressRequest>();

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
