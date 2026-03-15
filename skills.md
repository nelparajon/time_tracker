# TimeTracker – Copilot Skills

## Project Type

Desktop time tracking application.

Technology stack:

* .NET
* C#
* SQLite
* Entity Framework Core
* Avalonia UI (MVVM)

The application is **local-first** and runs entirely on the user's machine.

---

# Solution Structure

The solution is composed of the following projects.

### TimeTracker.Core

Domain layer.

Contains:

* Aggregate Roots
* Entities
* Value Objects
* Repository interfaces (IRepositories)
* Domain logic

Rules:

* No EF Core
* No Avalonia
* No logging frameworks
* No infrastructure dependencies

Entities encapsulate behavior and enforce invariants.

---

### TimeTracker.UseCases

Application layer.

Contains:

* UseCases
* Commands
* Application services
* DTOs used by commands

Responsibilities:

* Orchestrate domain logic
* Use repository interfaces from Core
* Coordinate application workflows

Rules:

* No EF Core
* No Avalonia
* No DbContext access

Use cases depend on:

TimeTracker.Core

---

### TimeTracker.Infrastructure

Persistence and data access layer.

Contains:

* AppDbContext
* EF Core configurations
* Migrations
* Repository implementations
* Query services
* DTOs used for queries
* Query mappings

Important:

Queries return **DTOs optimized for UI consumption**, not domain entities.

Infrastructure depends on:

TimeTracker.Core

---

### TimeTracker.UI

User interface project.

Technology:

Avalonia UI
MVVM pattern

Contains:

* Views
* ViewModels

Responsibilities:

* UI state
* User interaction
* Calling UseCases

Rules:

* ViewModels call UseCases
* ViewModels must not access DbContext
* ViewModels must not access Infrastructure directly
* ViewModels should use DTOs returned from queries

UI depends on:

TimeTracker.UseCases

---

# Dependency Rules

Dependencies must follow this direction:

UI → UseCases → Core
Infrastructure → Core

Infrastructure must not be referenced from UI.

---

# Query Pattern

Queries are implemented in Infrastructure.

They:

* Use EF Core
* Return DTOs
* Do not return domain entities

Example queries:

GetProjectsQuery
GetTasksForProjectQuery
GetTimeEntriesQuery

Queries are optimized for read performance.

---

# Global Usings

The solution uses **GlobalUsings.cs** files.

Each project contains a file named:

GlobalUsings.cs

These define the namespaces available across the entire project.

Copilot should:

* Prefer global usings
* Avoid adding `using` statements to individual files when a global using already exists

Example:

global using System;
global using System.Collections.Generic;
global using System.Threading.Tasks;

---

# Time Tracking Domain

Main domain concepts:

Client
Project
Task
TimeEntry

Relationships:

Client → Projects
Project → Tasks
Task → TimeEntries

A TimeEntry represents a tracked time interval.

Properties:

StartTime
EndTime
Duration

Active timers may have EndTime = null.

---

# Coding Conventions

General rules:

* Prefer async methods
* Use dependency injection
* Keep classes small and focused
* Avoid static services

Naming conventions:

UseCases:

CreateProjectUseCase
DeleteProjectUseCase
StartTimerUseCase
StopTimerUseCase

DTOs:

ProjectDto
TaskDto
TimeEntryDto

ViewModels:

ProjectsViewModel
TimerViewModel

---

# Avalonia MVVM Guidelines

ViewModels:

* Contain UI state
* Call UseCases
* Expose ObservableCollection for lists

Business logic must not be placed in ViewModels.

Example pattern:

ViewModel → UseCase → Repository → Domain

---

# Copilot Guidance

When generating code:

Prefer:

* UseCases for application actions
* DTOs for UI communication
* Repository interfaces from Core
* Dependency Injection

Avoid:

* Using DbContext in UI
* Returning EF entities to UI
* Mixing domain logic with UI logic
* Adding redundant using statements if GlobalUsings are present
