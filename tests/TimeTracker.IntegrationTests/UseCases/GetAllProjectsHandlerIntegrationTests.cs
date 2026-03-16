namespace TimeTracker.IntegrationTests.UseCases;

public class GetAllProjectsHandlerIntegrationTests : IntegrationTestBase
{
    private readonly ProjectRepository _projectRepository;
    private readonly ClientRepository _clientRepository;
    private readonly GetAllProjectsHandler _handler;

    public GetAllProjectsHandlerIntegrationTests()
    {
        _projectRepository = new ProjectRepository(Context);
        _clientRepository = new ClientRepository(Context);
        _handler = new GetAllProjectsHandler(_projectRepository, _clientRepository);
    }

    [Fact]
    public async Task Handle_WithOnePersistedProject_ReturnsMappedDto()
    {
        // Arrange
        var project = new Project(new ProjectName("Persisted Project"), "Integration Description");
        await _projectRepository.AddAsync(project, CancellationToken.None);

        // Act
        var result = await _handler.Handle(new GetAllProjectsQuery(), CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
        var dto = result.First();
        dto.ProjectId.Should().Be(project.ProjectId);
        dto.Name.Should().Be("Persisted Project");
        dto.Description.Should().Be("Integration Description");
        dto.ClientName.Should().BeNull();
        dto.TimeSessions.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_WithProjectAssignedToClient_ReturnsClientName()
    {
        // Arrange
        var client = new Client("Acme Corp");
        await _clientRepository.AddAsync(client, CancellationToken.None);

        var project = new Project(new ProjectName("Client Project"), null, client.Id);
        await _projectRepository.AddAsync(project, CancellationToken.None);

        // Act
        var result = await _handler.Handle(new GetAllProjectsQuery(), CancellationToken.None);

        // Assert
        var dto = result.First();
        dto.Name.Should().Be("Client Project");
        dto.ClientName.Should().Be("Acme Corp");
    }

    [Fact]
    public async Task Handle_WithMultipleProjects_ReturnsAllDtos()
    {
        // Arrange
        await _projectRepository.AddAsync(new Project(new ProjectName("Project One")), CancellationToken.None);
        await _projectRepository.AddAsync(new Project(new ProjectName("Project Two")), CancellationToken.None);

        // Act
        var result = await _handler.Handle(new GetAllProjectsQuery(), CancellationToken.None);

        // Assert
        result.Should().HaveCount(2);
        result.Select(d => d.Name).Should().BeEquivalentTo(["Project One", "Project Two"]);
    }
}
