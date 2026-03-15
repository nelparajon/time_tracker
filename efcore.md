# EF Core Skill

Entity Framework Core is used only in TimeTracker.Infrastructure.

DbContext:

AppDbContext

Rules:

* DbContext must not be accessed outside Infrastructure.
* Repositories implement interfaces defined in Core.
* Entity configurations use IEntityTypeConfiguration.

Query guidelines:

* Use AsNoTracking for read queries.
* Return DTO projections.
* Avoid loading full aggregates when unnecessary.

Example query pattern:

_context.Projects
.AsNoTracking()
.Select(p => new ProjectDto
{
Id = p.Id,
Name = p.Name
});
