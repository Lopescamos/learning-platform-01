namespace si730ebu20241d958.API.Observability.Domain.Model.ValueObjects;

/// <summary>Value object referencing a Thing's serial number from the Inventory bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public record ThingSerialNumber
{
    /// <summary>The UUID value of the referenced Thing's serial number.</summary>
    public Guid Value { get; }

    /// <summary>Default constructor for EF Core.</summary>
    public ThingSerialNumber() => Value = Guid.Empty;

    /// <summary>Creates a ThingSerialNumber from an existing Guid.</summary>
    /// <param name="value">A non-empty Guid.</param>
    /// <exception cref="ArgumentException">Thrown when value is empty.</exception>
    public ThingSerialNumber(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("ThingSerialNumber cannot be an empty Guid.");
        Value = value;
    }

    /// <inheritdoc />
    public override string ToString() => Value.ToString();
}
