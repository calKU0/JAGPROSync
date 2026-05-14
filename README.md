# JAGPROSync

JAGPROSync is a background utility (.NET Worker Service) designed for automatic data synchronization (e.g., products).

## Solution Structure

The project consists of the following components (following Clean Architecture / Separation of Concerns):

*   **JAGPROSync.Service** - The main Worker Service application. It manages the application lifecycle (startup, background execution, shutdown), configuration, and dependency injection. It contains the main `Worker` which cyclically triggers the `SyncService` to perform the actual synchronization.
*   **JAGPROSync.Infrastructure** - The infrastructure layer. It typically contains implementations for database access, external APIs (e.g., XL API service), and other technological details.
*   **JAGPROSync.Contracts** - The contracts layer. It defines interfaces (e.g., `IXlApiService`), data models, and DTOs that are shared across different layers of the application. This enables loose coupling between services and infrastructure.

## Features

*   **Automatic Synchronization:** The service cyclically runs the product synchronization process (`SyncService.SyncProducts`), based on the provided settings.
*   **XL API Integration:** Upon startup, the application logs into the XL system using `IXlApiService`.
*   **Fault Tolerance:** The service catches exceptions during synchronization cycles, allowing it to continue operating while logging issues.
*   **Scheduling:** The worker verifies if synchronization has already occurred on the current day. If so, it waits for the defined interval.

## Technologies

*   .NET Worker Service
*   C#

## License

This project is **proprietary and confidential**.

It was developed for a client and is **not permitted to be shared, redistributed, or used** without explicit written permission from the owner.

See [LICENSE](LICENSE) for details.

---

© 2026-present [calKU0](https://github.com/calKU0)