using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[JsonConverter(
    typeof(PaypointAddressSetResponseLocationSource.PaypointAddressSetResponseLocationSourceSerializer)
)]
[Serializable]
public readonly record struct PaypointAddressSetResponseLocationSource : IStringEnum
{
    public static readonly PaypointAddressSetResponseLocationSource Paypoint = new(Values.Paypoint);

    public static readonly PaypointAddressSetResponseLocationSource Business = new(Values.Business);

    public PaypointAddressSetResponseLocationSource(string value)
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
    public static PaypointAddressSetResponseLocationSource FromCustom(string value)
    {
        return new PaypointAddressSetResponseLocationSource(value);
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

    public static bool operator ==(
        PaypointAddressSetResponseLocationSource value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        PaypointAddressSetResponseLocationSource value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(PaypointAddressSetResponseLocationSource value) =>
        value.Value;

    public static explicit operator PaypointAddressSetResponseLocationSource(string value) =>
        new(value);

    internal class PaypointAddressSetResponseLocationSourceSerializer
        : JsonConverter<PaypointAddressSetResponseLocationSource>
    {
        public override PaypointAddressSetResponseLocationSource Read(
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
            return new PaypointAddressSetResponseLocationSource(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            PaypointAddressSetResponseLocationSource value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override PaypointAddressSetResponseLocationSource ReadAsPropertyName(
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
            return new PaypointAddressSetResponseLocationSource(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            PaypointAddressSetResponseLocationSource value,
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
        public const string Paypoint = "paypoint";

        public const string Business = "business";
    }
}
