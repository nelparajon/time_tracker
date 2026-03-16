using System;
using System.Collections.Generic;
using System.Text;
using TimeTracker.Core.Clients;

namespace TimeTracker.Core.IRepositories;

public interface IClientRepository
{

  Task<Client?> GetByIdAsync(Guid clientId, CancellationToken cancellationToken);

  Task AddAsync(Client client, CancellationToken cancellationToken);

  Task UpdateAsync(Client client, CancellationToken cancellationToken);

  Task DeleteAsync(Guid clientId, CancellationToken cancellationToken);

  Task<IEnumerable<Client>> GetAllAsync(CancellationToken cancellationToken);




}
