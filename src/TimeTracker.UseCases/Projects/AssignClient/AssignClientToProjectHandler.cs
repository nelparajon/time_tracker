using TimeTracker.Core.IRepositories;

namespace TimeTracker.UseCases.Projects.AssignClient;

public class AssignClientToProjectHandler : IRequestHandler<AssignClientToProjectCommand>
{
  private readonly IProjectRepository _projectRepository;

  public AssignClientToProjectHandler(IProjectRepository projectRepository)
  {
    _projectRepository = projectRepository;
  }

  public async Task Handle(AssignClientToProjectCommand request, CancellationToken cancellationToken)
  {
    await _projectRepository.AddClientToProject(
      request.ProjectId,
      request.ClientId,
      cancellationToken);
  }
}
