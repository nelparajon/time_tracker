using TimeTracker.Core.Projects;

namespace TimeTracker.UseCases.Projects.Create;

/// <summary>
/// Crea un nuevo proyecto, opcionalmente asociado a un cliente.
/// </summary>
public record CreateProjectCommand(
  ProjectName Name,
  string? Description,
  Guid? ClientId = null) : IRequest<Project>;
