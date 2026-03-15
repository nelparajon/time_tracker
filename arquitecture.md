# Architecture Skill

The project follows a layered architecture.

Projects in the solution:

TimeTracker.Core
Contains domain logic:

* Aggregate roots
* Entities
* Value objects
* Repository interfaces

TimeTracker.UseCases
Application layer containing UseCases.

TimeTracker.Infrastructure
Contains persistence logic:

* EF Core DbContext
* Repository implementations
* Query services
* DTO projections

TimeTracker.UI
Avalonia UI using MVVM.

Dependency direction:

UI → UseCases → Core
Infrastructure → Core

Important rules:

* UI must not reference Infrastructure.
* Domain must not depend on EF Core.
* UseCases orchestrate domain logic.
* Infrastructure implements repository interfaces.
