using TimeTracker.Core.IRepositories;
using TimeTracker.Core.Projects;

namespace TimeTracker.UseCases.Projects.StartSession;

public class StartProjectSessionHandler : IRequestHandler<StartProjectSessionCommand, Project>
{
  private readonly IProjectRepository _projectRepository;

  public StartProjectSessionHandler(IProjectRepository projectRepository)
  {
    _projectRepository = projectRepository;
  }

  public async Task<Project> Handle(StartProjectSessionCommand request, CancellationToken cancellationToken)
  {
    var project = await _projectRepository.GetByIdAsync(request.ProjectId, cancellationToken);

    if (project is null)
      throw new KeyNotFoundException($"No existe el proyecto '{request.ProjectId}'.");

    project.StartSession(DateTimeOffset.UtcNow);

    await _projectRepository.UpdateAsync(project, cancellationToken);

    return project;
  }
}
