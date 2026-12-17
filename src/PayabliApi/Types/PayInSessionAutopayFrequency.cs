using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[JsonConverter(typeof(PayInSessionAutopayFrequency.PayInSessionAutopayFrequencySerializer))]
[Serializable]
public readonly record struct PayInSessionAutopayFrequency : IStringEnum
{
    public static readonly PayInSessionAutopayFrequency Weekly = new(Values.Weekly);

    public static readonly PayInSessionAutopayFrequency Every2Weeks = new(Values.Every2Weeks);

    public static readonly PayInSessionAutopayFrequency Monthly = new(Values.Monthly);

    public static readonly PayInSessionAutopayFrequency Every3Months = new(Values.Every3Months);

    public static readonly PayInSessionAutopayFrequency Every6Months = new(Values.Every6Months);

    public static readonly PayInSessionAutopayFrequency Annually = new(Values.Annually);

    public PayInSessionAutopayFrequency(string value)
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
    public static PayInSessionAutopayFrequency FromCustom(string value)
    {
        return new PayInSessionAutopayFrequency(value);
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

    public static bool operator ==(PayInSessionAutopayFrequency value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(PayInSessionAutopayFrequency value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(PayInSessionAutopayFrequency value) => value.Value;

    public static explicit operator PayInSessionAutopayFrequency(string value) => new(value);

    internal class PayInSessionAutopayFrequencySerializer
        : JsonConverter<PayInSessionAutopayFrequency>
    {
        public override PayInSessionAutopayFrequency Read(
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
            return new PayInSessionAutopayFrequency(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            PayInSessionAutopayFrequency value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override PayInSessionAutopayFrequency ReadAsPropertyName(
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
            return new PayInSessionAutopayFrequency(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            PayInSessionAutopayFrequency value,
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
        public const string Weekly = "weekly";

        public const string Every2Weeks = "every2weeks";

        public const string Monthly = "monthly";

        public const string Every3Months = "every3months";

        public const string Every6Months = "every6months";

        public const string Annually = "annually";
    }
}
