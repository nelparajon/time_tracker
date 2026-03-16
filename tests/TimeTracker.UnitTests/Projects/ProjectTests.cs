namespace TimeTracker.UnitTests.Projects;

public class ProjectTests
{
    [Fact]
    public void Constructor_WithValidNameAndDescription_CreatesProject()
    {
        // Arrange
        var name = new ProjectName("Test Project");

        // Act
        var project = new Project(name, "Some description");

        // Assert
        project.ProjectId.Should().NotBeEmpty();
        project.Name.Value.Should().Be("Test Project");
        project.Description.Should().Be("Some description");
        project.ClientId.Should().BeNull();
        project.CurrentSession.Should().BeNull();
        project.TimeSessions.Should().BeEmpty();
    }

    [Fact]
    public void Constructor_WithNullName_ThrowsArgumentNullException()
    {
        // Arrange & Act
        var act = () => new Project(null!, null);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Constructor_WithClientId_SetsClientId()
    {
        // Arrange
        var clientId = Guid.NewGuid();

        // Act
        var project = new Project(new ProjectName("Project"), null, clientId);

        // Assert
        project.ClientId.Should().Be(clientId);
    }

    [Fact]
    public void AssignClient_UpdatesClientId()
    {
        // Arrange
        var project = new Project(new ProjectName("Project"));
        var clientId = Guid.NewGuid();

        // Act
        project.AssignClient(clientId);

        // Assert
        project.ClientId.Should().Be(clientId);
    }

    [Fact]
    public void RemoveClient_ClearsClientId()
    {
        // Arrange
        var clientId = Guid.NewGuid();
        var project = new Project(new ProjectName("Project"), null, clientId);

        // Act
        project.RemoveClient();

        // Assert
        project.ClientId.Should().BeNull();
    }
}
