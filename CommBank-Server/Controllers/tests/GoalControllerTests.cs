using CommBank.Controllers;
using CommBank.Models;
using CommBank.Services;
using Moq;
using Xunit;

namespace CommBank.Tests.Controllers;

public class GoalControllerTests
{
	private readonly Mock<IGoalsService> _goalsServiceMock;
    private readonly Mock<IUsersService> _usersServiceMock;
    private readonly GoalController _controller;

    private const string SampleUserId = "65a1b2c3d4e5f60718293a4b";

    public GoalControllerTests()
    {
        _goalsServiceMock = new Mock<IGoalsService>();
        _usersServiceMock = new Mock<IUsersService>();
        _controller = new GoalController(_goalsServiceMock.Object, _usersServiceMock.Object);
    }

    [Fact]
    public async Task GetForUser_WhenGoalsExist_ReturnsListOfGoals()
    {
        // Arrange
        var expectedGoals = new List<Goal>
        {
            new() { Id = "65a1b2c3d4e5f60718293a41", UserId = SampleUserId },
            new() { Id = "65a1b2c3d4e5f60718293a42", UserId = SampleUserId }
        };

        _goalsServiceMock
            .Setup(s => s.GetForUserAsync(SampleUserId))
            .ReturnsAsync(expectedGoals);

        // Act
        var result = await _controller.GetForUser(SampleUserId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result!.Count);
        Assert.Equal(expectedGoals, result);
        _goalsServiceMock.Verify(s => s.GetForUserAsync(SampleUserId), Times.Once);
    }

    [Fact]
    public async Task GetForUser_WhenUserHasNoGoals_ReturnsEmptyList()
    {
        // Arrange
        _goalsServiceMock
            .Setup(s => s.GetForUserAsync(SampleUserId))
            .ReturnsAsync(new List<Goal>());

        // Act
        var result = await _controller.GetForUser(SampleUserId);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result!);
        _goalsServiceMock.Verify(s => s.GetForUserAsync(SampleUserId), Times.Once);
    }

    [Fact]
    public async Task GetForUser_WhenServiceReturnsNull_ReturnsNull()
    {
        // Arrange
        _goalsServiceMock
            .Setup(s => s.GetForUserAsync(SampleUserId))
            .ReturnsAsync((List<Goal>?)null);

        // Act
        var result = await _controller.GetForUser(SampleUserId);

        // Assert
        Assert.Null(result);
        _goalsServiceMock.Verify(s => s.GetForUserAsync(SampleUserId), Times.Once);
    }

    [Fact]
    public async Task GetForUser_WhenServiceThrowsException_PropagatesException()
    {
        // Arrange
        _goalsServiceMock
            .Setup(s => s.GetForUserAsync(SampleUserId))
            .ThrowsAsync(new InvalidOperationException("Database unavailable"));

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _controller.GetForUser(SampleUserId));

        Assert.Equal("Database unavailable", exception.Message);
        _goalsServiceMock.Verify(s => s.GetForUserAsync(SampleUserId), Times.Once);
    }
}