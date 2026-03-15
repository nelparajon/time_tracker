using System;
using System.Collections.Generic;
using System.Text;
using TimeTracker.Infrastructure.Repositories;

namespace TimeTracker.Infrastructure.Data.Queries;

public class ClientsQuery : IClientsQueryRepositories
{

  private readonly AppDbContext _dbContext;

  public ClientsQuery(AppDbContext context) 
  {
    _dbContext = context;
  }
  public async Task<List<ClientDTO>> GetClientsListAsync()
  {
    return await _dbContext.Clients
        .Select(c => new ClientDTO(
            c.ClientName,
            c.Projects.Count
        ))
        .ToListAsync();
  }

}
