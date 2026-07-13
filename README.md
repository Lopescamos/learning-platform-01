# LetPot.Platform.u20241d958 — LetPot Operation Data System API

## Description

RESTful API backend for LetPot, a smart gardening brand that makes growing vegetables and fruits easy and
enjoyable. This API supports the LetPot Operation Data System, handling telemetry data records emitted by
smart self-watering planters and the allocation of pots to customers.

The solution follows Domain-Driv}en Design with a layered architecture (Domain, Application, Infrastructure,
Interfaces), CQRS, an Anti-Corruption Layer (ACL) between bounded contexts, and integration events via
Cortex.Mediator.

## Bounded Contexts

- **Telemetry**: Manages `DataRecord` aggregates (POST `/api/v1/data-records`). Emits the
  `DataRecordRegisteredEvent` integration event and uses an ACL to verify the referenced pot exists in Allocation.
- **Allocation**: Manages `Pot` aggregates (GET `/api/v1/pots`). Exposes an ACL facade and handles the
  integration event to keep each pot's preferred humidity level in sync.
- **Shared**: Provides common value objects (`MacAddress`), the integration event, base infrastructure, and error handling.

## Endpoints

- `POST /api/v1/data-records` — Register a new data record
- `GET /api/v1/pots` — Retrieve all pots

## Business Rules

1. `macAddress` and `potMacAddress` must be valid MAC address formats.
2. `customerId` must be positive.
3. `targetHumidityLevel` must be between 40.0 and 90.0.
4. `currentHumidityLevel` must be positive.
5. `emittedAt` cannot be later than the current date; accepted as `yyyy-MM-dd HH:mm:ss`.
6. `operationMode` and `operationPhase` are provided as strings and mapped to their enums.
7. A data record can only be registered if its `potMacAddress` matches an existing pot (verified via ACL).
8. After registration, a `DataRecordRegisteredEvent` is emitted; Allocation updates the pot's preferred humidity
   level when it differs from the record's target humidity level.
9. Pots are automatically seeded on startup when the table is empty.

## Features

- Swagger/OpenAPI documentation at `/swagger`
- Localized responses via `Accept-Language` header (EN, EN-US, ES, ES-PE); default is English
- MySQL persistence in schema `let_pot` with snake_case, pluralized tables
- Automatic migration and pot seeding on startup

## Author

**Kevin Lopez**
Student Code: u20241d958
Course: 1ASI0730 — Aplicaciones Web
Universidad Peruana de Ciencias Aplicadas (UPC)
