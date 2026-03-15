using System;
using System.Collections.Generic;
using System.Text;
using TimeTracker.Core.IRepositories;
using TimeTracker.Core.Projects;

namespace TimeTracker.UseCases.Projects.Create;

public class CreateProjectHandler : IRequestHandler<CreateProjectCommand, Project>
{
  private readonly IProjectRepository _projectRepository;

  public CreateProjectHandler(IProjectRepository projectRepository)
  {
    _projectRepository = projectRepository;
  }

  public async Task<Project> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
  {
    var project = new Project(request.Name, request.Description, request.ClientId);
    await _projectRepository.AddAsync(project, cancellationToken);
    return project;
  }
}
