namespace TimeTracker.UseCases.Projects.List;

public record GetAllProjectsQuery : IRequest<IEnumerable<ProjectDto>>;
