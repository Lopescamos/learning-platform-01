using si730ebu20241d958.API.Shared.Domain.Model.Entities;

namespace si730ebu20241d958.API.Observability.Domain.Model.Aggregates;

/// <summary>Audit fields for the ThingState aggregate.</summary>
/// <remarks>Kevin Lopez</remarks>
public partial class ThingState : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}
