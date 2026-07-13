namespace eb12258u20241d958.API.Assets.Domain.Model;

/// <summary>Error codes for the Assets bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public enum AssetsError
{
    None,
    DuplicateVehiclePlate,
    InvalidBusData,
    BusNotFound,
    OperationCancelled,
    DatabaseError,
    InternalServerError
}
