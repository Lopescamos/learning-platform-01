namespace si730ebu20241d958.API.Inventory.Domain.Model.ValueObjects;

/// <summary>Value object representing an IRRIOT-generated device serial number (UUID).</summary>
/// <remarks>Kevin Lopez</remarks>
public record SerialNumber
{
    /// <summary>The UUID value of the serial number.</summary>
    public Guid Value { get; }

    /// <summary>Default constructor for EF Core.</summary>
    public SerialNumber() => Value = Guid.Empty;

    /// <summary>Generates a new SerialNumber.</summary>
    public static SerialNumber NewSerialNumber() => new(Guid.NewGuid());

    /// <summary>Creates a SerialNumber from an existing Guid.</summary>
    /// <param name="value">A non-empty Guid.</param>
    /// <exception cref="ArgumentException">Thrown when value is empty.</exception>
    public SerialNumber(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("SerialNumber cannot be an empty Guid.");
        Value = value;
    }

    /// <inheritdoc />
    public override string ToString() => Value.ToString();
}
