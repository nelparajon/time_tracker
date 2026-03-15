using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using TimeTracker.Core.Projects;

namespace TimeTracker.Core.IRepositories;

public interface IProjectRepository
{

  Task<Project?> GetByIdAsync(Guid projectId, CancellationToken ct);
  Task AddAsync(Project project, CancellationToken ct);

  Task DeleteAsync(Guid projectId, CancellationToken ct);

  Task UpdateAsync(Project project, CancellationToken ct);

  Task<IEnumerable<Project>> GetAllAsync(CancellationToken ct);

  Task AddClientToProject(Guid projectId, Guid clientId, CancellationToken ct);


}
