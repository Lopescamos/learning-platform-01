using si730ebu20241d958.API.Shared.Domain.Model.Entities;

namespace si730ebu20241d958.API.Inventory.Domain.Model.Aggregates;

/// <summary>Audit fields for the Thing aggregate.</summary>
/// <remarks>Kevin Lopez</remarks>
public partial class Thing : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}
