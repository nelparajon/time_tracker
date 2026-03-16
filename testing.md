# Testing Guidelines

Testing is organized into three test projects.

Test projects:

* TimeTracker.Unit.Tests
* TimeTracker.Integration.Tests
* TimeTracker.Functional.Tests

---

# TestDbContextFactory

Integration and Functional tests must use a shared helper class called:

TestDbContextFactory

Location:

tests/TimeTracker.Integration.Tests/Infrastructure/TestDbContextFactory.cs

If this class does not exist, create it.

Implementation requirements:

* Use SQLite in-memory database.
* Use a persistent open connection.
* Ensure the database is created before running tests.

Example pattern:

1. Create a connection:

new SqliteConnection("DataSource=:memory:")

2. Open the connection before configuring DbContext.

3. Configure DbContext using that connection.

4. Call:

context.Database.EnsureCreated()

Do NOT use:

UseInMemoryDatabase()

because it does not behave like a real relational database.

---

# TimeTracker.Unit.Tests

Unit tests should:

* Test domain entities
* Test value objects
* Test UseCases

Rules:

* Mock repository interfaces
* Do not access the database
* Do not use EF Core

Example mocks:

IProjectRepository
ITimeEntryRepository

Use:

* Moq
  or
* NSubstitute

---

# TimeTracker.Integration.Tests

Integration tests should verify:

* EF Core repository implementations
* DbContext configuration
* Query projections

Rules:

* Use SQLite in-memory with TestDbContextFactory
* Do not mock DbContext
* Use real repositories

---

# TimeTracker.Functional.Tests

Functional tests verify complete workflows.

Examples:

* CreateProject scenario
* StartTimer scenario
* StopTimer scenario

Rules:

* Use real UseCases
* Use real infrastructure
* Use TestDbContextFactory for database

Functional tests should validate behaviour through queries.

---

# Testing Stack

Framework:

xUnit

Assertions:

FluentAssertions

Mocking:

Moq or NSubstitute
