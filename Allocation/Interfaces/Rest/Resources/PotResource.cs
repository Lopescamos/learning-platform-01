namespace LetPot.Platform.u20241d958.Allocation.Interfaces.Rest.Resources;

/// <summary>Resource returned for a Pot (audit fields excluded).</summary>
/// <remarks>Kevin Lopez</remarks>
public record PotResource(
    int Id,
    string MacAddress,
    int CustomerId,
    decimal PreferredHumidityLevel);
