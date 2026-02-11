using System;
using System.Collections.Generic;
using System.Text;
using TimeTracker.Core.IRepositories;
using TimeTracker.Core.Projects;
using TimeTracker.Infrastructure.Data;

namespace TimeTracker.Infrastructure.Repositories;

public class RepositoryProject : IProjectRepository
{

  private readonly AppDbContext _dbContext;

  public RepositoryProject(AppDbContext dbContext)
  {
    _dbContext = dbContext;
  }

  public Task AddAsync(Project project)
  {
    throw new NotImplementedException();
  }

  public Task DeleteAsync(Guid projectId)
  {
    throw new NotImplementedException();
  }

  public Task<Project?> GetByIdAsync(Guid projectId)
  {
    throw new NotImplementedException();
  }

  public Task UpdateAsync(Project project)
  {
    throw new NotImplementedException();
  }
}
