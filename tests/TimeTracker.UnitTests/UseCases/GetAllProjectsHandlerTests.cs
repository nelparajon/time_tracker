namespace TimeTracker.UnitTests.UseCases;

public class GetAllProjectsHandlerTests
{
    private readonly IProjectRepository _projectRepository;
    private readonly IClientRepository _clientRepository;
    private readonly GetAllProjectsHandler _handler;

    public GetAllProjectsHandlerTests()
    {
        _projectRepository = Substitute.For<IProjectRepository>();
        _clientRepository = Substitute.For<IClientRepository>();
        _handler = new GetAllProjectsHandler(_projectRepository, _clientRepository);
    }

    [Fact]
    public async Task Handle_WithNoProjects_ReturnsEmptyCollection()
    {
        // Arrange
        _projectRepository.GetAllAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IEnumerable<Project>>([]));
        _clientRepository.GetAllAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IEnumerable<Client>>([]));

        // Act
        var result = await _handler.Handle(new GetAllProjectsQuery(), CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_WithOneProject_ReturnsMappedDto()
    {
        // Arrange
        var project = new Project(new ProjectName("Test Project"), "A description");
        _projectRepository.GetAllAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IEnumerable<Project>>([project]));
        _clientRepository.GetAllAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IEnumerable<Client>>([]));

        // Act
        var result = await _handler.Handle(new GetAllProjectsQuery(), CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
        var dto = result.First();
        dto.ProjectId.Should().Be(project.ProjectId);
        dto.Name.Should().Be("Test Project");
        dto.Description.Should().Be("A description");
        dto.ClientName.Should().BeNull();
        dto.TimeSessions.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_WithProjectLinkedToClient_ReturnsClientName()
    {
        // Arrange
        var client = new Client("Acme Corp");
        var project = new Project(new ProjectName("Client Project"), null, client.Id);
        _projectRepository.GetAllAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IEnumerable<Project>>([project]));
        _clientRepository.GetAllAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IEnumerable<Client>>([client]));

        // Act
        var result = await _handler.Handle(new GetAllProjectsQuery(), CancellationToken.None);

        // Assert
        result.First().ClientName.Should().Be("Acme Corp");
    }

    [Fact]
    public async Task Handle_WithProjectWithoutClient_ReturnsNullClientName()
    {
        // Arrange
        var project = new Project(new ProjectName("Solo Project"), null);
        _projectRepository.GetAllAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IEnumerable<Project>>([project]));
        _clientRepository.GetAllAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IEnumerable<Client>>([]));

        // Act
        var result = await _handler.Handle(new GetAllProjectsQuery(), CancellationToken.None);

        // Assert
        result.First().ClientName.Should().BeNull();
    }
}
