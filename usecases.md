# UseCase Pattern Skill

Application actions are implemented as UseCases.

Each UseCase represents a single application action.

Examples:

CreateProjectUseCase
DeleteProjectUseCase
StartTimerUseCase
StopTimerUseCase

Rules:

* Use dependency injection.
* Depend on repository interfaces from Core.
* Do not depend on DbContext.
* Prefer async methods.

UseCases coordinate domain operations but do not contain persistence logic.

Example flow:

UseCase → Repository Interface → Infrastructure Implementation
