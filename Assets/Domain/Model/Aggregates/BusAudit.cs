using eb12258u20241d958.API.Shared.Domain.Model.Entities;

namespace eb12258u20241d958.API.Assets.Domain.Model.Aggregates;

/// <summary>Audit fields for the Bus aggregate.</summary>
/// <remarks>Kevin Lopez</remarks>
public partial class Bus : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}
