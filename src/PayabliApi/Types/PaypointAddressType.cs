using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[JsonConverter(typeof(PaypointAddressType.PaypointAddressTypeSerializer))]
[Serializable]
public readonly record struct PaypointAddressType : IStringEnum
{
    public static readonly PaypointAddressType Physical = new(Values.Physical);

    public static readonly PaypointAddressType Billing = new(Values.Billing);

    public static readonly PaypointAddressType Mailing = new(Values.Mailing);

    public static readonly PaypointAddressType Shipping = new(Values.Shipping);

    public static readonly PaypointAddressType Remittance = new(Values.Remittance);

    public PaypointAddressType(string value)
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
    public static PaypointAddressType FromCustom(string value)
    {
        return new PaypointAddressType(value);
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

    public static bool operator ==(PaypointAddressType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(PaypointAddressType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(PaypointAddressType value) => value.Value;

    public static explicit operator PaypointAddressType(string value) => new(value);

    internal class PaypointAddressTypeSerializer : JsonConverter<PaypointAddressType>
    {
        public override PaypointAddressType Read(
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
            return new PaypointAddressType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            PaypointAddressType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override PaypointAddressType ReadAsPropertyName(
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
            return new PaypointAddressType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            PaypointAddressType value,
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
        public const string Physical = "physical";

        public const string Billing = "billing";

        public const string Mailing = "mailing";

        public const string Shipping = "shipping";

        public const string Remittance = "remittance";
    }
}
