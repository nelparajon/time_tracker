using TimeTracker.Core.Clients;
using TimeTracker.Core.IRepositories;
using TimeTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace TimeTracker.Infrastructure.Repositories;

public class ClientRepository : IClientRepository
{

  private readonly AppDbContext _dbContext;

  public ClientRepository(AppDbContext dbContext)
  {
    _dbContext = dbContext;
  }
  public Task<Client?> GetByIdAsync(Guid clientId, CancellationToken cancellationToken) =>
      _dbContext.Clients.FirstOrDefaultAsync(c => c.Id == clientId, cancellationToken);

  public Task AddAsync(Client client, CancellationToken ct)
  {
    _dbContext.Clients.Add(client);
    return _dbContext.SaveChangesAsync(ct);
  }

  public Task UpdateAsync(Client client, CancellationToken ct)
  {
    _dbContext.Clients.Update(client);
    return _dbContext.SaveChangesAsync(ct);
  }

  public async Task DeleteAsync(Guid clientId, CancellationToken ct)
  {
    var client = await GetByIdAsync(clientId, ct);

    if (client is null)
      return;

    _dbContext.Clients.Remove(client);
    await _dbContext.SaveChangesAsync(ct);
  }

  public async Task<IEnumerable<Client>> GetAllAsync(CancellationToken cancellationToken) =>
    await _dbContext.Clients.ToListAsync(cancellationToken);
}
