using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[JsonConverter(typeof(SessionComponentType.SessionComponentTypeSerializer))]
[Serializable]
public readonly record struct SessionComponentType : IStringEnum
{
    public static readonly SessionComponentType Payin = new(Values.Payin);

    public SessionComponentType(string value)
    {
        Value = value;
    }

    /// <summary>
    /// The string value of the enum.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Create a string enum with the given value.
    /// </summary>
    public static SessionComponentType FromCustom(string value)
    {
        return new SessionComponentType(value);
    }

    public bool Equals(string? other)
    {
        return Value.Equals(other);
    }

    /// <summary>
    /// Returns the string value of the enum.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }

    public static bool operator ==(SessionComponentType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(SessionComponentType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(SessionComponentType value) => value.Value;

    public static explicit operator SessionComponentType(string value) => new(value);

    internal class SessionComponentTypeSerializer : JsonConverter<SessionComponentType>
    {
        public override SessionComponentType Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON value could not be read as a string."
                );
            return new SessionComponentType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            SessionComponentType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override SessionComponentType ReadAsPropertyName(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON property name could not be read as a string."
                );
            return new SessionComponentType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            SessionComponentType value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value);
        }
    }

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string Payin = "payin";
    }
}
