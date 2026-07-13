namespace eb12258u20241d958.API.Shared.Domain.Model.Entities;

/// <summary>Marks an entity as carrying audit timestamps managed by the persistence layer.</summary>
/// <remarks>Kevin Lopez</remarks>
public interface IAuditableEntity
{
    DateTimeOffset? CreatedAt { get; set; }
    DateTimeOffset? UpdatedAt { get; set; }
}
