namespace TimeTracker.UseCases.Projects.AssignClient;

public record AssignClientToProjectCommand(Guid ProjectId, Guid ClientId) : IRequest;
