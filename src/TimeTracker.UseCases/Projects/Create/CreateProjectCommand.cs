using TimeTracker.Core.Projects;

namespace TimeTracker.UseCases.Projects.Create;

/// <summary>
/// Create a new Project.
/// </summary>
/// <param name="Name"></param>
public record CreateProjectCommand(ProjectName Name, string? Description);
