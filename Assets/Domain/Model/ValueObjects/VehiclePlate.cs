using System.Text.RegularExpressions;

namespace eb12258u20241d958.API.Assets.Domain.Model.ValueObjects;

/// <summary>Value object holding a valid vehicle plate (format: three uppercase letters, a hyphen and four digits).</summary>
/// <remarks>Kevin Lopez</remarks>
public partial record VehiclePlate
{
    /// <summary>The vehicle plate string value (e.g. ABC-1234).</summary>
    public string Value { get; }

    /// <summary>Default constructor for EF Core.</summary>
    public VehiclePlate() => Value = string.Empty;

    /// <summary>Creates a VehiclePlate, validating the format.</summary>
    /// <param name="value">A valid vehicle plate string.</param>
    /// <exception cref="ArgumentException">Thrown when the format is invalid.</exception>
    public VehiclePlate(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !PlateRegex().IsMatch(value))
            throw new ArgumentException($"Invalid vehicle plate format: '{value}'. Expected format: ABC-1234.");
        Value = value;
    }

    /// <inheritdoc />
    public override string ToString() => Value;

    [GeneratedRegex("^[A-Z]{3}-[0-9]{4}$", RegexOptions.Compiled)]
    private static partial Regex PlateRegex();
}
