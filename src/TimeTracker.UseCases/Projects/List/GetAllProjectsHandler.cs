using TimeTracker.Core.IRepositories;

namespace TimeTracker.UseCases.Projects.List;

public class GetAllProjectsHandler : IRequestHandler<GetAllProjectsQuery, IEnumerable<ProjectDto>>
{
  private readonly IProjectRepository _projectRepository;
  private readonly IClientRepository _clientRepository;

  public GetAllProjectsHandler(IProjectRepository projectRepository, IClientRepository clientRepository)
  {
    _projectRepository = projectRepository;
    _clientRepository = clientRepository;
  }

  public async Task<IEnumerable<ProjectDto>> Handle(GetAllProjectsQuery request, CancellationToken cancellationToken)
  {
    var projects = await _projectRepository.GetAllAsync(cancellationToken);
    var clients = await _clientRepository.GetAllAsync(cancellationToken);
    var clientMap = clients.ToDictionary(c => c.Id, c => c.ClientName);

    return projects.Select(p => new ProjectDto(
      p.ProjectId,
      p.Name.Value,
      p.Description,
      p.ClientId.HasValue ? clientMap.GetValueOrDefault(p.ClientId.Value) : null,
      p.TimeSessions.Select(ts => new TimeSessionDto(ts.Id, ts.StartedAt, ts.EndedAt, ts.Duration)).ToList()
    ));
  }
}
