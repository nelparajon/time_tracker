using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TimeTracker.Core.IRepositories;
using TimeTracker.Core.Projects;
using TimeTracker.Infrastructure.Data;
using TimeTracker.Infrastructure.Repositories;
using TimeTracker.UseCases.Projects.Create;
using TimeTracker.UseCases.Projects.List;

namespace TimeTracker.FunctionalTests.Projects;

// xUnit creates one instance per test method, so each test gets its own
// in-memory database and ServiceProvider – full isolation with no shared state.
public class ProjectWorkflowTests : IDisposable
{
    private readonly ServiceProvider _serviceProvider;
    private readonly SqliteConnection _connection;

    public ProjectWorkflowTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var services = new ServiceCollection();
        services.AddDbContext<AppDbContext>(options => options.UseSqlite(_connection));
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IClientRepository, ClientRepository>();
        services.AddScoped<CreateProjectHandler>();
        services.AddScoped<GetAllProjectsHandler>();

        _serviceProvider = services.BuildServiceProvider();

        using var scope = _serviceProvider.CreateScope();
        scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();
    }

    [Fact]
    public async Task CreateProject_ThenQuery_ReturnsCreatedProject()
    {
        // Arrange
        using var scope = _serviceProvider.CreateScope();
        var createHandler = scope.ServiceProvider.GetRequiredService<CreateProjectHandler>();
        var queryHandler = scope.ServiceProvider.GetRequiredService<GetAllProjectsHandler>();

        var command = new CreateProjectCommand(new ProjectName("Functional Project"), "Workflow Description");

        // Act
        var created = await createHandler.Handle(command, CancellationToken.None);
        var projects = await queryHandler.Handle(new GetAllProjectsQuery(), CancellationToken.None);

        // Assert
        created.ProjectId.Should().NotBeEmpty();
        projects.Should().HaveCount(1);
        var dto = projects.First();
        dto.ProjectId.Should().Be(created.ProjectId);
        dto.Name.Should().Be("Functional Project");
        dto.Description.Should().Be("Workflow Description");
    }

    [Fact]
    public async Task CreateMultipleProjects_ThenQuery_ReturnsAll()
    {
        // Arrange
        using var scope = _serviceProvider.CreateScope();
        var createHandler = scope.ServiceProvider.GetRequiredService<CreateProjectHandler>();
        var queryHandler = scope.ServiceProvider.GetRequiredService<GetAllProjectsHandler>();

        // Act
        await createHandler.Handle(new CreateProjectCommand(new ProjectName("Project A"), null), CancellationToken.None);
        await createHandler.Handle(new CreateProjectCommand(new ProjectName("Project B"), null), CancellationToken.None);
        var projects = await queryHandler.Handle(new GetAllProjectsQuery(), CancellationToken.None);

        // Assert
        projects.Should().HaveCount(2);
        projects.Select(p => p.Name).Should().BeEquivalentTo(["Project A", "Project B"]);
    }

    [Fact]
    public async Task CreateProject_WithInvalidName_ThrowsBeforePersisting()
    {
        // Arrange
        using var scope = _serviceProvider.CreateScope();
        var createHandler = scope.ServiceProvider.GetRequiredService<CreateProjectHandler>();
        var queryHandler = scope.ServiceProvider.GetRequiredService<GetAllProjectsHandler>();

        var invalidCommand = new CreateProjectCommand(null!, null);

        // Act
        var act = async () => await createHandler.Handle(invalidCommand, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ArgumentNullException>();
        var projects = await queryHandler.Handle(new GetAllProjectsQuery(), CancellationToken.None);
        projects.Should().BeEmpty();
    }

    public void Dispose()
    {
        _serviceProvider.Dispose();
        _connection.Dispose();
        GC.SuppressFinalize(this);
    }
}
