using LetPot.Platform.u20241d958.Shared.Domain.Model.Entities;

namespace LetPot.Platform.u20241d958.Telemetry.Domain.Model.Aggregates;

/// <summary>Audit fields for the DataRecord aggregate.</summary>
/// <remarks>Kevin Lopez</remarks>
public partial class DataRecord : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}
