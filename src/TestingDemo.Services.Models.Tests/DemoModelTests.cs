using TestingDemo.Services.Mappers;

namespace TestingDemo.Services.Models.Tests;

// UNIT TESTS
// Deze testen 1 methode.

public class DemoModelTests_Unit
{
    [Theory]
    [InlineData("Test", "TestTest")]
    [InlineData("123", "123123")]
    [InlineData("Chloorfluorkoolwaterstofverbinding", "ChloorfluorkoolwaterstofverbindingChloorfluorkoolwaterstofverbinding")]
    public void GivenAnyInputString_WhenInitializingModel_ThenDuplicatedValueMatches(string input, string expected)
    {
        // Arrange
        var model = new DemoModel
        {
            SomeProp = input
        };

        // Act
        var actual = model.GetDuplicatedPropValue();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void GivenModelWithoutId_WhenMappingToContract_ShouldThrow()
    {
        // Arrange
        var model = new DemoModel
        {
            SomeProp = "breakme"
        };

        // Act 
        // Dit is geen echte act, wel een declaratie van de act logica. 
        // Alternatief is Act & Assert in 1 stap doen.
        void action() => model.AsContract();

        // Assert
        Assert.Throws<IdExpectedMappingException>(action);
    }
}
