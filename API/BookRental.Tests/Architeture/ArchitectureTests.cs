using NetArchTest.Rules;

namespace BookRental.Tests.Architeture;

public class ArchitectureTests
{
    [Fact]
    public void Domain_Should_Not_Depend_On_Other_Layers()
    {
        // Arrange
        var domainAssembly = typeof(Domain.Entities.Book).Assembly;

        // Act
        var result = Types.InAssembly(domainAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                // Domain must be independent from other layers
                "BookRental.Application",
                "BookRental.Infrastructure",
                "BookRental.Api")
            .GetResult();

        // Assert
        var failing = result.FailingTypeNames ?? Array.Empty<string>();
        Assert.True(result.IsSuccessful, $"Domain layer has forbidden dependencies:{Environment.NewLine}{string.Join(Environment.NewLine, failing)}");
    }
}
