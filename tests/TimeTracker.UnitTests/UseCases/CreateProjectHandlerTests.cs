namespace TimeTracker.UnitTests.UseCases;

public class CreateProjectHandlerTests
{
    private readonly IProjectRepository _repository;
    private readonly CreateProjectHandler _handler;

    public CreateProjectHandlerTests()
    {
        _repository = Substitute.For<IProjectRepository>();
        _handler = new CreateProjectHandler(_repository);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ReturnsCreatedProject()
    {
        // Arrange
        var command = new CreateProjectCommand(new ProjectName("New Project"), "A description");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.ProjectId.Should().NotBeEmpty();
        result.Name.Value.Should().Be("New Project");
        result.Description.Should().Be("A description");
    }

    [Fact]
    public async Task Handle_WithValidCommand_PersistsProjectViaRepository()
    {
        // Arrange
        var command = new CreateProjectCommand(new ProjectName("New Project"), null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        await _repository.Received(1).AddAsync(result, CancellationToken.None);
    }

    [Fact]
    public async Task Handle_WithClientId_CreatesProjectWithClientAssigned()
    {
        // Arrange
        var clientId = Guid.NewGuid();
        var command = new CreateProjectCommand(new ProjectName("Client Project"), null, clientId);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.ClientId.Should().Be(clientId);
    }

    [Fact]
    public async Task Handle_WithNullName_ThrowsArgumentNullException()
    {
        // Arrange
        var command = new CreateProjectCommand(null!, null);

        // Act
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ArgumentNullException>();
    }
}
