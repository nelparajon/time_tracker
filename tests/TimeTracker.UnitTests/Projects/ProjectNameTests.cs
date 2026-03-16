namespace TimeTracker.UnitTests.Projects;

public class ProjectNameTests
{
    [Fact]
    public void Constructor_WithValidName_CreatesWithCorrectValue()
    {
        // Arrange & Act
        var name = new ProjectName("My Project");

        // Assert
        name.Value.Should().Be("My Project");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithEmptyOrWhiteSpace_ThrowsArgumentException(string value)
    {
        // Arrange & Act
        var act = () => new ProjectName(value);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Constructor_WithNull_ThrowsArgumentException()
    {
        // Arrange & Act
        var act = () => new ProjectName(null!);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Constructor_WithNameExceedingMaxLength_ThrowsArgumentException()
    {
        // Arrange
        var longName = new string('x', ProjectName.MaxLength + 1);

        // Act
        var act = () => new ProjectName(longName);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Constructor_WithNameAtExactMaxLength_Succeeds()
    {
        // Arrange
        var maxName = new string('x', ProjectName.MaxLength);

        // Act
        var result = new ProjectName(maxName);

        // Assert
        result.Value.Should().HaveLength(ProjectName.MaxLength);
    }
}
