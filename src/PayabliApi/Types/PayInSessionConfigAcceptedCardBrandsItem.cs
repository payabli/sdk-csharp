using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[JsonConverter(
    typeof(PayInSessionConfigAcceptedCardBrandsItem.PayInSessionConfigAcceptedCardBrandsItemSerializer)
)]
[Serializable]
public readonly record struct PayInSessionConfigAcceptedCardBrandsItem : IStringEnum
{
    public static readonly PayInSessionConfigAcceptedCardBrandsItem Visa = new(Values.Visa);

    public static readonly PayInSessionConfigAcceptedCardBrandsItem Mastercard = new(
        Values.Mastercard
    );

    public static readonly PayInSessionConfigAcceptedCardBrandsItem Amex = new(Values.Amex);

    public static readonly PayInSessionConfigAcceptedCardBrandsItem Discover = new(Values.Discover);

    public static readonly PayInSessionConfigAcceptedCardBrandsItem Jcb = new(Values.Jcb);

    public static readonly PayInSessionConfigAcceptedCardBrandsItem Diners = new(Values.Diners);

    public PayInSessionConfigAcceptedCardBrandsItem(string value)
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
    public static PayInSessionConfigAcceptedCardBrandsItem FromCustom(string value)
    {
        return new PayInSessionConfigAcceptedCardBrandsItem(value);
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
        PayInSessionConfigAcceptedCardBrandsItem value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        PayInSessionConfigAcceptedCardBrandsItem value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(PayInSessionConfigAcceptedCardBrandsItem value) =>
        value.Value;

    public static explicit operator PayInSessionConfigAcceptedCardBrandsItem(string value) =>
        new(value);

    internal class PayInSessionConfigAcceptedCardBrandsItemSerializer
        : JsonConverter<PayInSessionConfigAcceptedCardBrandsItem>
    {
        public override PayInSessionConfigAcceptedCardBrandsItem Read(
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
            return new PayInSessionConfigAcceptedCardBrandsItem(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            PayInSessionConfigAcceptedCardBrandsItem value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override PayInSessionConfigAcceptedCardBrandsItem ReadAsPropertyName(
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
            return new PayInSessionConfigAcceptedCardBrandsItem(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            PayInSessionConfigAcceptedCardBrandsItem value,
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
        public const string Visa = "Visa";

        public const string Mastercard = "Mastercard";

        public const string Amex = "Amex";

        public const string Discover = "Discover";

        public const string Jcb = "Jcb";

        public const string Diners = "Diners";
    }
}
