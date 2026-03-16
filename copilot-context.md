# Copilot Project Context – TimeTracker

This document describes how new features should be implemented in the TimeTracker project.

The application follows a pragmatic Domain Driven Design architecture with separate projects for domain, application, infrastructure, and UI.

Projects:

TimeTracker.Core
TimeTracker.UseCases
TimeTracker.Infrastructure
TimeTracker.UI

---

# Typical Feature Implementation

When implementing a new feature, follow this order.

1. Domain model (Core)
2. Repository interface (Core)
3. UseCase (UseCases)
4. Repository implementation (Infrastructure)
5. Query DTO if needed (Infrastructure)
6. ViewModel usage (UI)

---

# Domain Layer (TimeTracker.Core)

The domain layer contains entities and aggregate roots.

Rules:

* Entities encapsulate behavior.
* Avoid public setters.
* Constructors enforce invariants.
* Do not reference EF Core or UI frameworks.

Example entities:

Client
Project
Task
TimeEntry

Example domain rule:

Only one active TimeEntry may exist for a task.

---

# Repository Interfaces

Repository interfaces live in the Core project.

Example:

IProjectRepository
ITaskRepository
ITimeEntryRepository

Repositories expose domain operations.

Example methods:

Add
Remove
GetById
GetActiveTimeEntry

Repositories return domain entities.

---

# UseCases

UseCases orchestrate application actions.

Examples:

CreateProjectUseCase
StartTimerUseCase
StopTimerUseCase

Rules:

* One responsibility per UseCase
* Use dependency injection
* Depend on repository interfaces
* Prefer async methods

UseCases should not depend on EF Core.

Example flow:

UseCase → Repository → Domain Entity

---

# Infrastructure

Infrastructure implements persistence and queries.

Contains:

AppDbContext
EF Core configurations
Repository implementations
Query services

Queries return DTOs optimized for UI consumption.

Example DTO:

ProjectDto
{
Guid Id
string Name
}

Query pattern:

Use AsNoTracking for read queries and project directly to DTOs.

---

# UI Layer

The UI uses Avalonia with MVVM.

Structure:

Views
ViewModels

ViewModels responsibilities:

* Manage UI state
* Call UseCases
* Expose ObservableCollection for lists

ViewModels must not contain domain logic.

Flow:

View → ViewModel → UseCase → Repository → Domain

---

# Solution Structure

The repository contains a single .NET solution.

Solution file:

TimeTracker.slnx

Location:

Repository root.

Agents analyzing the project should use this solution file to discover all projects and dependencies.

If the solution file needs to be located dynamically, search for:

*.slnx

---

# Time Tracking Rules

A TimeEntry represents a time interval.

Fields:

StartTime
EndTime

If EndTime is null, the timer is running.

Starting a timer:

* Creates a TimeEntry
* Sets StartTime
* Leaves EndTime null

Stopping a timer:

* Sets EndTime
* Calculates duration

Only one active timer may exist per task.

---

# Testing Strategy

The project uses three test layers.

Unit tests:

Test domain logic and UseCases using mocked repositories.

Integration tests:

Test EF Core repositories and DbContext behavior.

Functional tests:

Test full workflows across UseCases and infrastructure.

Testing stack:

xUnit
FluentAssertions
Moq or NSubstitute
