using CommBank.Controllers;
using CommBank.Services;
using CommBank.Models;
using CommBank.Tests.Fake;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace CommBank.Tests;

public class TagControllerTests
{
    private readonly FakeCollections collections;

    public TagControllerTests()
    {
        collections = new();
    }

    [Fact]
    public async Task GetAll()
    {
        // Arrange
        var tags = collections.GetTags();

        ITagsService service =
            new FakeTagsService(tags, tags[0]);

        TagController controller = new(service);

        var httpContext = new DefaultHttpContext();
        controller.ControllerContext.HttpContext = httpContext;

        // Act
        var result = await controller.Get();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(tags.Count, result.Count);

        for (int i = 0; i < tags.Count; i++)
        {
            Assert.Equal(tags[i].Id, result[i].Id);
            Assert.Equal(tags[i].Name, result[i].Name);
        }
    }

    [Fact]
    public async Task Get()
    {
        // Arrange
        var tags = collections.GetTags();

        ITagsService service =
            new FakeTagsService(tags, tags[0]);

        TagController controller = new(service);

        var httpContext = new DefaultHttpContext();
        controller.ControllerContext.HttpContext = httpContext;

        // Act
        var result = await controller.Get(tags[0].Id!);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);

        Assert.IsAssignableFrom<Tag>(okResult.Value);
        Assert.Equal(tags[0], okResult.Value);
        Assert.NotEqual(tags[1], okResult.Value);
    }
}