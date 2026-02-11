using TimeTracker.Core.Projects;
using TimeTracker.Core.Sessions;

namespace TimeTracker.UseCases.Projects;
public record ProjectDto(Guid ProjectId, ProjectName Name, string Description, IReadOnlyCollection<TimeSession> TimeSessions);
