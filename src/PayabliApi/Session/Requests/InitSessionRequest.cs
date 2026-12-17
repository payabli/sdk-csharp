using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[Serializable]
public record InitSessionRequest
{
    /// <summary>
    /// The embedded components to initialize in this session. A session
    /// can hold up to 20 components.
    /// </summary>
    [JsonPropertyName("components")]
    public IEnumerable<SessionComponent> Components { get; set; } = new List<SessionComponent>();

    [JsonPropertyName("entryPoint")]
    public required string EntryPoint { get; set; }

    /// <summary>
    /// The origins of the pages that can embed this session's components,
    /// such as `https://checkout.example.com`. The components don't render
    /// on any other origin.
    ///
    /// Each origin is a scheme and host, with an optional port and no path,
    /// query, or wildcard. Use `https`. For local development, plain `http`
    /// works only with a host on your own machine, such as
    /// `http://localhost:5173`. List up to 10 origins.
    /// </summary>
    [JsonPropertyName("allowedParentOrigins")]
    public IEnumerable<string> AllowedParentOrigins { get; set; } = new List<string>();

    [JsonPropertyName("theme")]
    public SessionTheme? Theme { get; set; }

    /// <summary>
    /// Arbitrary key-value data to associate with the session.
    /// </summary>
    [JsonPropertyName("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
