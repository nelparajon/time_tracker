namespace TimeTracker.IntegrationTests.Infrastructure;

public class ProjectRepositoryTests : IntegrationTestBase
{
    private readonly ProjectRepository _repository;

    public ProjectRepositoryTests()
    {
        _repository = new ProjectRepository(Context);
    }

    [Fact]
    public async Task AddAsync_WithValidProject_CanBeRetrievedById()
    {
        // Arrange
        var project = new Project(new ProjectName("Integration Test"), "Description");

        // Act
        await _repository.AddAsync(project, CancellationToken.None);

        // Assert – fresh context to confirm data came from SQLite, not the change tracker
        using var freshContext = CreateFreshContext();
        var found = await new ProjectRepository(freshContext)
            .GetByIdAsync(project.ProjectId, CancellationToken.None);

        found.Should().NotBeNull();
        found!.Name.Value.Should().Be("Integration Test");
        found.Description.Should().Be("Description");
    }

    [Fact]
    public async Task GetAllAsync_AfterAddingTwoProjects_ReturnsBoth()
    {
        // Arrange
        await _repository.AddAsync(new Project(new ProjectName("Alpha")), CancellationToken.None);
        await _repository.AddAsync(new Project(new ProjectName("Beta")), CancellationToken.None);

        // Act
        using var freshContext = CreateFreshContext();
        var result = await new ProjectRepository(freshContext)
            .GetAllAsync(CancellationToken.None);

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(p => p.Name.Value == "Alpha");
        result.Should().Contain(p => p.Name.Value == "Beta");
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistentId_ReturnsNull()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var result = await _repository.GetByIdAsync(nonExistentId, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task DeleteAsync_WithExistingProject_RemovesIt()
    {
        // Arrange
        var project = new Project(new ProjectName("To Delete"));
        await _repository.AddAsync(project, CancellationToken.None);

        // Act
        await _repository.DeleteAsync(project.ProjectId, CancellationToken.None);

        // Assert
        using var freshContext = CreateFreshContext();
        var result = await new ProjectRepository(freshContext)
            .GetByIdAsync(project.ProjectId, CancellationToken.None);

        result.Should().BeNull();
    }
}
