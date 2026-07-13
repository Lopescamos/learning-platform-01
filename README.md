# eb12258u20241d958.API — FIRSTstudent Manufacturing Platform API

## Description

RESTful API backend for FIRSTstudent, the largest provider of student transportation services in North America.
This API supports the FIRSTstudent Manufacturing Platform, handling the buses fleet and the assignment of students
to buses.

The solution follows Domain-Driven Design with a layered architecture (Domain, Application, Infrastructure,
Interfaces), CQRS, and an Anti-Corruption Layer (ACL) between bounded contexts.

## Bounded Contexts

- **Assets**: Manages `Bus` aggregates. Exposes POST `/api/v1/buses` and GET `/api/v1/buses/{busId}`. Provides an
  ACL facade so other contexts can query bus capacity.
- **Operations**: Manages the `Assignment` aggregate and the `Student` entity. Exposes
  POST `/api/v1/buses/{busId}/assignments`. Uses the Assets ACL to validate bus existence and seat capacity.
- **Shared**: Base infrastructure, persistence, localization and error handling.

## Business Rules

- A `vehiclePlate` must be unique and match the format `ABC-1234`.
- `districtId` valid values are 1, 2 or 3; `fuelTankType` valid values are A, B, C or D; `totalSeats` between 20 and 40.
- A student can only be assigned once.
- Students sharing the same `parentId` must be assigned to the same bus.
- Assignments to a bus must not exceed its `totalSeats`.
- `assignedAt` is populated automatically at registration time.
- The ten students are seeded automatically at startup using EF Core `UseSeeding`.

## Persistence

- MySQL, schema `first_student`. Tables use snake_case, plural names, `id` as primary key.

## Technologies

- C#, .NET, ASP.NET Core, Entity Framework Core (MySQL), Swashbuckle (OpenAPI), Cortex.Mediator.

## Author

Kevin Lopez — u20241d958
