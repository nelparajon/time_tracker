using System;
using System.Collections.Generic;
using System.Text;
using TimeTracker.Core.Clients;
using TimeTracker.Core.IRepositories;
using TimeTracker.Infrastructure.Data;

namespace TimeTracker.Infrastructure.Repositories;

public class ClientRepository : IClientRepository
{

  private readonly AppDbContext _dbContext;

  public ClientRepository(AppDbContext dbContext)
  {
      _dbContext = dbContext;
  }
  public Task<Client?> GetByIdAsync(Guid clientId)
  {
      throw new NotImplementedException();
  }

  public Task AddAsync(Client client, CancellationToken ct)
  {
      _dbContext.Clients.Add(client);
      return _dbContext.SaveChangesAsync(ct);
  }

  public Task UpdateAsync(Client client)
  {
      throw new NotImplementedException();
  }

  public Task DeleteAsync(Guid clientId)
  {
      throw new NotImplementedException();
  }

  public Task<IEnumerable<Client>> GetAllAsync()
  {
      throw new NotImplementedException();
  }
}
