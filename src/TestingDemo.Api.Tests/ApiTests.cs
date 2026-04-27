using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using TestingDemo.Api.Contracts;

namespace TestingDemo.Api.Tests;


// API TESTS
// Test een Api Endpoint met zo min mogelijk mocking.

public class ApiTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task GivenId1_WhenGettingSingle_ShouldReturnExpectedEquivalent()
    {
        // Arrange
        var client = factory.CreateClient();
        var expected = new DemoResponseContract(1, "SomeValue");

        // Act
        var response = await client.GetAsync("/demos/1");
        var responseCode = response.StatusCode;
        var responseContent = await response.Content.ReadFromJsonAsync<DemoResponseContract>();

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, responseCode);
        Assert.Equivalent(expected, responseContent);
    }
}