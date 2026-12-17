using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[JsonConverter(typeof(PayInSessionConfigMethodsItem.PayInSessionConfigMethodsItemSerializer))]
[Serializable]
public readonly record struct PayInSessionConfigMethodsItem : IStringEnum
{
    public static readonly PayInSessionConfigMethodsItem Card = new(Values.Card);

    public static readonly PayInSessionConfigMethodsItem Ach = new(Values.Ach);

    public static readonly PayInSessionConfigMethodsItem Check = new(Values.Check);

    public static readonly PayInSessionConfigMethodsItem Applepay = new(Values.Applepay);

    public static readonly PayInSessionConfigMethodsItem Googlepay = new(Values.Googlepay);

    public PayInSessionConfigMethodsItem(string value)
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
    public static PayInSessionConfigMethodsItem FromCustom(string value)
    {
        return new PayInSessionConfigMethodsItem(value);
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

    public static bool operator ==(PayInSessionConfigMethodsItem value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(PayInSessionConfigMethodsItem value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(PayInSessionConfigMethodsItem value) => value.Value;

    public static explicit operator PayInSessionConfigMethodsItem(string value) => new(value);

    internal class PayInSessionConfigMethodsItemSerializer
        : JsonConverter<PayInSessionConfigMethodsItem>
    {
        public override PayInSessionConfigMethodsItem Read(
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
            return new PayInSessionConfigMethodsItem(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            PayInSessionConfigMethodsItem value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override PayInSessionConfigMethodsItem ReadAsPropertyName(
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
            return new PayInSessionConfigMethodsItem(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            PayInSessionConfigMethodsItem value,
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
        public const string Card = "card";

        public const string Ach = "ach";

        public const string Check = "check";

        public const string Applepay = "applepay";

        public const string Googlepay = "googlepay";
    }
}
