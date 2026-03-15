# Testing Skill

Testing is organized into three test projects.

TimeTracker.Unit.Tests

Purpose:

* Test domain entities
* Test value objects
* Test UseCase logic using mocked repositories

These tests must not access the database.

---

TimeTracker.Integration.Tests

Purpose:

* Test EF Core repositories
* Test DbContext configuration
* Test query services

Integration tests may use SQLite in-memory database.

---

TimeTracker.Functional.Tests

Purpose:

* Test full application workflows
* Execute UseCases with real infrastructure
* Verify results using queries

---

Testing stack:

Framework: xUnit
Assertions: FluentAssertions
Mocking: Moq or NSubstitute
