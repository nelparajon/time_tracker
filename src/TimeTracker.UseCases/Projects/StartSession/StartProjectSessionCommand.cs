namespace TimeTracker.UseCases.Projects.StartSession;

public record StartProjectSessionCommand(Guid ProjectId) : IRequest<Project>;
