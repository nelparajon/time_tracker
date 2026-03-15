using TimeTracker.Core.Projects;
using TimeTracker.Core.Sessions;

namespace TimeTracker.UseCases.Projects;

public record TimeSessionDto(
  Guid Id,
  DateTimeOffset StartedAt,
  DateTimeOffset EndedAt,
  TimeSpan Duration);

public record ProjectDto(
  Guid ProjectId,
  string Name,
  string? Description,
  string ClientName,
  IReadOnlyCollection<TimeSessionDto> TimeSessions);
