using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TimeTracker.Core.IRepositories;
using TimeTracker.Core.Projects;
using TimeTracker.Infrastructure.Data;

namespace TimeTracker.Infrastructure.Repositories;

public class ProjectRepository : IProjectRepository
{
  private readonly AppDbContext _dbContext;

  public ProjectRepository(AppDbContext dbContext)
  {
    _dbContext = dbContext;
  }

  public Task<Project?> GetByIdAsync(Guid projectId, CancellationToken cancellationToken) =>
    _dbContext.Projects
      .Include(p => p.TimeSessions)
      .FirstOrDefaultAsync(p => p.ProjectId == projectId, cancellationToken);

  public Task AddAsync(Project project, CancellationToken cancellationToken)
  {
    _dbContext.Projects.Add(project);
    return _dbContext.SaveChangesAsync(cancellationToken);
  }

  public Task UpdateAsync(Project project, CancellationToken cancellationToken)
  {
    _dbContext.Projects.Update(project);
    return _dbContext.SaveChangesAsync(cancellationToken);
  }

  public async Task<IEnumerable<Project>> GetAllAsync(CancellationToken ct) =>
    await _dbContext.Projects
      .Include(p => p.TimeSessions)
      .ToListAsync(ct);

  public async Task DeleteAsync(Guid projectId, CancellationToken cancellationToken)
  {
    var project = await _dbContext.Projects
      .FirstOrDefaultAsync(p => p.ProjectId == projectId, cancellationToken);

    if (project is null)
      return;

    _dbContext.Projects.Remove(project);
    await _dbContext.SaveChangesAsync(cancellationToken);
  }

  public async Task AddClientToProject(Guid projectId, Guid clientId, CancellationToken ct)
  {
    var project = await _dbContext.Projects
      .FirstOrDefaultAsync(p => p.ProjectId == projectId, ct);

    if (project is null)
      throw new KeyNotFoundException($"No existe el proyecto '{projectId}'.");

    var clientExists = await _dbContext.Clients
      .AnyAsync(c => c.Id == clientId, ct);

    if (!clientExists)
      throw new KeyNotFoundException($"No existe el cliente '{clientId}'.");

    project.AssignClient(clientId);

    await _dbContext.SaveChangesAsync(ct);
  }
}
