namespace LetPot.Platform.u20241d958.Allocation.Interfaces.Acl;

/// <summary>Anti-Corruption Layer facade exposing Allocation capabilities to other bounded contexts.</summary>
/// <remarks>Kevin Lopez</remarks>
public interface IAllocationContextFacade
{
    /// <summary>Checks whether a pot with the given MAC address exists.</summary>
    /// <param name="macAddress">The MAC address to check.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if a pot exists with that MAC address.</returns>
    Task<bool> ExistsPotByMacAddress(string macAddress, CancellationToken cancellationToken);
}
