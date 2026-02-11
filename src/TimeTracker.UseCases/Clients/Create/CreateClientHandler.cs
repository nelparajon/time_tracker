using TimeTracker.Core.IRepositories;

namespace TimeTracker.UseCases.Clients.Create;

public class CreateClientHandler : IRequestHandler<CreateClientCommand, Client>
{
  private readonly IClientRepository _repository;

  public CreateClientHandler(IClientRepository repository)
  {
    _repository = repository;
  }

  public async Task<Client> Handle(CreateClientCommand request, CancellationToken cancellationToken)
  {
    var newClient = new Client(request.ClientName);
    await _repository.AddAsync(newClient, cancellationToken);
    return newClient;
  }
}
