using System;
using System.Collections.Generic;
using System.Text;
using TimeTracker.Core.Clients;

namespace TimeTracker.Core.IRepositories;

public interface IClientRepository
{

  Task<Client?> GetByIdAsync(Guid clientId);

  Task AddAsync(Client client, CancellationToken cancellationToken);

  Task UpdateAsync(Client client);

  Task DeleteAsync(Guid clientId);

  Task<IEnumerable<Client>> GetAllAsync();



}
