# si730ebu20241d958.API — IRRIOT Embedded IoT System API

## Description

RESTful API backend for IRRIOT, a company that provides IoT-based wireless irrigation solutions.
This API supports the EasyIRRIOT platform, handling registration of IoT devices (Things) and their
telemetry states (ThingStates).

Built with Domain-Driven Design, CQRS, layered architecture, and an Anti-Corruption Layer between
the Inventory and Observability bounded contexts.

## Bounded Contexts

- **Inventory**: Manages `Thing` aggregates. Exposes an ACL facade to Observability for verifying
  Thing existence and updating operation mode.
- **Observability**: Manages `ThingState` aggregates. Uses the Inventory ACL to validate the
  referenced Thing and to keep its `operationMode` synced with the latest reported state.
- **Shared**: Base infrastructure, error handling, common localization.

## Endpoints

- `POST /api/v1/things` — Register a new IoT device (Thing)
- `GET /api/v1/things/{thingId}` — Retrieve a Thing by id
- `POST /api/v1/thing-states` — Register a new device state (ThingState)

## Business Rules

1. `serialNumber` is auto-generated on Thing creation (unique UUID).
2. `operationMode` defaults to `ScheduleDriven` if not specified.
3. `maximumTemperatureThreshold` must be a decimal between -40.00 and 85.00.
4. `minimumHumidityThreshold` must be a decimal between 0.00 and 100.00.
5. `currentOperationMode` must be an integer between 0 and 2 (matching EOperationMode).
6. `collectedAt` cannot be later than the current date.
7. A ThingState's `thingSerialNumber` must match an existing Thing (verified via ACL).
8. A ThingState cannot be added with a serial number + collectedAt combination that already exists.
9. When a ThingState is registered, the referenced Thing's `operationMode` is updated to reflect the
   reported `currentOperationMode` (via the Inventory ACL).

## Features

- Swagger/OpenAPI documentation at `/swagger`
- Localized responses via `Accept-Language` header (EN, EN-US, ES, ES-PE); default is English
- MySQL persistence in schema `irriot`

## Author

**Kevin Lopez**
Student Code: u20241d958
Course: 1ASI0730 — Aplicaciones Web
Universidad Peruana de Ciencias Aplicadas (UPC)
