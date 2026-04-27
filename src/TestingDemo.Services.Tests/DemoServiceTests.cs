using Moq;
using TestingDemo.Storage.Interfaces;
using TestingDemo.Storage.StorageModels;

namespace TestingDemo.Services.Tests;

public class DemoServiceTests
{
    [Fact]
    public void GivenANonExistingId_WhenGettingAnObject_ThenReturnsNullGracefully()
    {
        // Arrange
        var repositoryMock = new Mock<IDemoRepository>();
        repositoryMock.Setup(m => m.Read(It.IsAny<int>()))
            .Returns((DemoStorageModel?)null);

        var service = new DemoService(repositoryMock.Object);

        const int id = 1337;

        // Act
        var result = service.GetDemo(id);

        // Assert 1 - Is het resultaat wel degelijk null?
        Assert.Null(result);
        // Assert 2 - Heeft de service exact 1 call gemaakt naar de repo?
        repositoryMock.Verify(m => m.Read(id), Times.Exactly(1));
    }
}