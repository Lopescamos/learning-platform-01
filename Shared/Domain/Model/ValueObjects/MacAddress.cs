using System.Text.RegularExpressions;

namespace LetPot.Platform.u20241d958.Shared.Domain.Model.ValueObjects;

/// <summary>Value object holding a valid MAC address.</summary>
/// <remarks>Kevin Lopez</remarks>
public record MacAddress
{
    private static readonly Regex MacRegex =
        new("^([0-9A-Fa-f]{2}[-:]){5}([0-9A-Fa-f]{2})$", RegexOptions.Compiled);

    /// <summary>The MAC address string value.</summary>
    public string Address { get; }

    /// <summary>Default constructor for EF Core.</summary>
    public MacAddress() => Address = string.Empty;

    /// <summary>Creates a MacAddress, validating the format.</summary>
    /// <param name="address">A valid MAC address string.</param>
    /// <exception cref="ArgumentException">Thrown when the format is invalid.</exception>
    public MacAddress(string address)
    {
        if (string.IsNullOrWhiteSpace(address) || !MacRegex.IsMatch(address))
            throw new ArgumentException($"Invalid MAC address format: '{address}'.");
        Address = address;
    }

    /// <inheritdoc />
    public override string ToString() => Address;
}
