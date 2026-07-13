namespace si730ebu20241d958.API.Inventory.Domain.Model.Queries;

/// <summary>Query to retrieve a Thing by its serial number.</summary>
/// <remarks>Kevin Lopez</remarks>
public record GetThingBySerialNumberQuery(Guid SerialNumber);
