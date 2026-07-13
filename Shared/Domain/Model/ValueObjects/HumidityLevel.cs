namespace LetPot.Platform.u20241d958.Shared.Domain.Model.ValueObjects;

/// <summary>Value object representing a positive humidity level expressed as a percentage.</summary>
/// <remarks>Kevin Lopez</remarks>
public record HumidityLevel
{
    /// <summary>The humidity value (%). Must be positive.</summary>
    public decimal Value { get; }

    /// <summary>Default constructor for EF Core.</summary>
    public HumidityLevel() => Value = decimal.Zero;

    /// <summary>Creates a HumidityLevel, validating that the value is positive.</summary>
    /// <param name="value">A positive decimal value.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is not positive.</exception>
    public HumidityLevel(decimal value)
    {
        if (value <= decimal.Zero)
            throw new ArgumentOutOfRangeException(nameof(value),
                "Humidity level must be a positive value.");
        Value = value;
    }
}
