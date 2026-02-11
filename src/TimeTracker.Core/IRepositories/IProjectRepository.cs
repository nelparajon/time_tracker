using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using TimeTracker.Core.Projects;

namespace TimeTracker.Core.IRepositories;

public interface IProjectRepository
{

  Task<Project?> GetByIdAsync(Guid projectId);
  Task AddAsync(Project project);

  Task DeleteAsync(Guid projectId);

  Task UpdateAsync(Project project);


}
