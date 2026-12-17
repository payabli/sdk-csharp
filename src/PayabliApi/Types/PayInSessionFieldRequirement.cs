using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[JsonConverter(typeof(PayInSessionFieldRequirement.PayInSessionFieldRequirementSerializer))]
[Serializable]
public readonly record struct PayInSessionFieldRequirement : IStringEnum
{
    public static readonly PayInSessionFieldRequirement Required = new(Values.Required);

    public static readonly PayInSessionFieldRequirement Optional = new(Values.Optional);

    public static readonly PayInSessionFieldRequirement Hidden = new(Values.Hidden);

    public PayInSessionFieldRequirement(string value)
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
    public static PayInSessionFieldRequirement FromCustom(string value)
    {
        return new PayInSessionFieldRequirement(value);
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

    public static bool operator ==(PayInSessionFieldRequirement value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(PayInSessionFieldRequirement value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(PayInSessionFieldRequirement value) => value.Value;

    public static explicit operator PayInSessionFieldRequirement(string value) => new(value);

    internal class PayInSessionFieldRequirementSerializer
        : JsonConverter<PayInSessionFieldRequirement>
    {
        public override PayInSessionFieldRequirement Read(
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
            return new PayInSessionFieldRequirement(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            PayInSessionFieldRequirement value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override PayInSessionFieldRequirement ReadAsPropertyName(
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
            return new PayInSessionFieldRequirement(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            PayInSessionFieldRequirement value,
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
        public const string Required = "required";

        public const string Optional = "optional";

        public const string Hidden = "hidden";
    }
}
