# Copilot Instructions for TimeTracker

## Project Overview

TimeTracker is a local desktop time tracking application built with:

* .NET 8
* C#
* Avalonia UI
* Entity Framework Core
* SQLite

The solution follows a pragmatic Domain Driven Design architecture.

---

# Solution Structure

The solution contains the following projects.

TimeTracker.Core
Domain layer containing:

* Aggregate roots
* Entities
* Value objects
* Repository interfaces

TimeTracker.UseCases
Application layer containing:

* UseCases
* Application services
* Commands

TimeTracker.Infrastructure
Infrastructure layer containing:

* AppDbContext
* EF Core configurations
* Repository implementations
* Query services
* Query DTOs
* Migrations

TimeTracker.UI
User interface built with Avalonia using MVVM.

Test projects:

* TimeTracker.Unit.Tests
* TimeTracker.Integration.Tests
* TimeTracker.Functional.Tests

---

# Dependency Rules

Dependencies must follow this direction:

UI → UseCases → Core
Infrastructure → Core

Important restrictions:

* UI must not reference Infrastructure.
* Domain must not reference EF Core.
* UseCases must not depend on DbContext.
* ViewModels must not access repositories directly.

---

# Domain Guidelines

Domain code lives in **TimeTracker.Core**.

Rules:

* Entities encapsulate behavior.
* Avoid public setters.
* Constructors enforce invariants.
* Repository interfaces live in Core.
* Domain must not depend on EF Core or UI frameworks.

Prefer rich domain models instead of anemic models.

---

# UseCase Guidelines

Application actions are implemented as UseCases.

Examples:

CreateProjectUseCase
DeleteProjectUseCase
StartTimerUseCase
StopTimerUseCase

Rules:

* One responsibility per UseCase.
* Use dependency injection.
* Depend on repository interfaces from Core.
* Prefer async methods.
* Do not access DbContext directly.

UseCases orchestrate domain logic.

---

# EF Core Guidelines

EF Core is used only in **TimeTracker.Infrastructure**.

Rules:

* DbContext exists only in Infrastructure.
* Repositories implement interfaces from Core.
* Queries return DTO projections.
* Do not return domain entities from queries.

Query recommendations:

* Use AsNoTracking for read queries.
* Avoid loading full aggregates when unnecessary.
* Project directly to DTOs.

---

# Avalonia MVVM Guidelines

The UI is implemented with Avalonia using MVVM.

ViewModels:

* Call UseCases
* Expose ObservableCollection for lists
* Manage UI state

ViewModels must not:

* Access DbContext
* Access repositories directly
* Contain domain logic

Typical flow:

View → ViewModel → UseCase → Repository → Domain

---

# Global Usings

Each project uses a GlobalUsings.cs file.

Guidelines:

* Prefer global usings over local using statements.
* Avoid adding redundant using statements.

---

# Testing Guidelines

Testing is split into three projects.

Using TestDbContextFactory as public class. If this class doesn't exist, create it. 
With.
1. new SqliteConnection("DataSource=:memory:");
2. Make the connection open while testing.

TimeTracker.Unit.Tests

* Test domain entities
* Test value objects
* Test UseCase logic with mocked repositories

TimeTracker.Integration.Tests

* Test EF Core repositories
* Test DbContext configuration
* Use SQLite in-memory database

TimeTracker.Functional.Tests

* Test full application workflows
* Execute UseCases with real infrastructure
* Verify results through queries

Testing stack:

* xUnit
* FluentAssertions
* Moq or NSubstitute

---

# Code Style

General rules:

* Prefer async/await for I/O operations.
* Use dependency injection.
* Follow SOLID principles.
* Keep classes small and cohesive.
* Use meaningful domain names.

Naming conventions:

UseCases:

CreateProjectUseCase
StartTimerUseCase

DTOs:

ProjectDto
TaskDto
TimeEntryDto

ViewModels:

ProjectsViewModel
TimerViewModel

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

Fields:

StartTime
EndTime

If EndTime is null, the timer is running.

Duration is calculated from StartTime and EndTime.

Only one active TimeEntry should exist per task.

---
# Solution modifications

When changes to the solution are required:

Do not execute PowerShell scripts to manipulate the solution structure.

Use dotnet CLI commands instead.

Show the command before executing it.

If unsure about the solution structure, search the repository for the solution file before generating commands.