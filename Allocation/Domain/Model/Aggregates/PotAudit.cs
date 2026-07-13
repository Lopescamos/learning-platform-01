using LetPot.Platform.u20241d958.Shared.Domain.Model.Entities;

namespace LetPot.Platform.u20241d958.Allocation.Domain.Model.Aggregates;

/// <summary>Audit fields for the Pot aggregate.</summary>
/// <remarks>Kevin Lopez</remarks>
public partial class Pot : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}
