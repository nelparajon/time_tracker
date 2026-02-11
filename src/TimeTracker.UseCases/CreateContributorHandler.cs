/*using TimeTracker.Core.Projects;

namespace TimeTracker.UseCases.Projects.Create;

public class CreateProjectHandler(IRepository<Project> _repository)
  : ICommandHandler<CreateProjectCommand, Result<ProjectName>>
{
  public async ValueTask<Result<ProjectName>> Handle(CreateProjectCommand command,
    CancellationToken cancellationToken)
  {
    var newProject = new Project(command.Name.Value, command.Description);
    await _repository.AddAsync(newProject, cancellationToken);
    return newProject.Name;
  }

  public async ValueTask<Result<ProjectName>> ICommandHandler<CreateProjectCommand, Result<ProjectName>>.Handle(CreateProjectCommand command, CancellationToken cancellationToken)
  {
    var newProject = new Project(command.Name, command.Description);
    await _repository.AddAsync(newProject, cancellationToken);
    return newProject.Name;
  }
}*/
