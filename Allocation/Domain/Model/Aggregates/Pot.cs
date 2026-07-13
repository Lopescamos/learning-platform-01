using LetPot.Platform.u20241d958.Shared.Domain.Model.ValueObjects;

namespace LetPot.Platform.u20241d958.Allocation.Domain.Model.Aggregates;

/// <summary>Pot aggregate root for the Allocation bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public partial class Pot
{
    /// <summary>Surrogate primary key.</summary>
    public int Id { get; private set; }

    /// <summary>MAC address of the pot.</summary>
    public MacAddress MacAddress { get; private set; }

    /// <summary>Identifier of the owning customer.</summary>
    public int CustomerId { get; private set; }

    /// <summary>Preferred humidity level for the pot (%).</summary>
    public decimal PreferredHumidityLevel { get; private set; }

    /// <summary>Default constructor for EF Core.</summary>
    public Pot()
    {
        MacAddress = new MacAddress();
    }

    /// <summary>Creates a Pot with its MAC address, customer and preferred humidity level.</summary>
    /// <param name="macAddress">The pot's MAC address.</param>
    /// <param name="customerId">The owning customer id.</param>
    /// <param name="preferredHumidityLevel">The preferred humidity level.</param>
    public Pot(MacAddress macAddress, int customerId, decimal preferredHumidityLevel)
    {
        MacAddress = macAddress;
        CustomerId = customerId;
        PreferredHumidityLevel = preferredHumidityLevel;
    }

    /// <summary>Updates the preferred humidity level of the pot.</summary>
    /// <param name="preferredHumidityLevel">The new preferred humidity level.</param>
    public void UpdatePreferredHumidityLevel(decimal preferredHumidityLevel)
    {
        PreferredHumidityLevel = preferredHumidityLevel;
    }
}
