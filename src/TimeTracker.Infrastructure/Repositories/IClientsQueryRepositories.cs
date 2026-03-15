using System;
using System.Collections.Generic;
using System.Text;

namespace TimeTracker.Infrastructure.Repositories;

public interface IClientsQueryRepositories
{

  Task<List<ClientDTO>> GetClientsListAsync();

}
