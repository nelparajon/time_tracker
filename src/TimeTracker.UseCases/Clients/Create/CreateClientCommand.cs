using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using TimeTracker.Core.Clients;

namespace TimeTracker.UseCases.Clients.Create;

public record CreateClientCommand(string ClientName) : IRequest<Client>;
