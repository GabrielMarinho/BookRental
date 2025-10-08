using BookRental.Application.Endpoints.Books.List;
using BookRental.Domain.Entities;
using BookRental.Domain.Interfaces.Repository;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookRental.Tests.Endpoints.Books;

public class BookListEndpointTests
{
    private static (Mock<IBookRepository> repoMock, Mock<ILogger<BookListEndpoint>> loggerMock, BookListEndpoint sut) CreateSut(
        (int total, IEnumerable<Book>? books)? repoResult = null)
    {
        var repo = new Mock<IBookRepository>(MockBehavior.Strict);

        if (repoResult.HasValue)
        {
            repo.Setup(r => r.GetAllAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string?>()))
                .ReturnsAsync(repoResult.Value);
        }
        else
        {
            repo.Setup(r => r.GetAllAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string?>()))
                .ReturnsAsync((0, Enumerable.Empty<Book>()));
        }

        var logger = new Mock<ILogger<BookListEndpoint>>();

        var endpoint = new BookListEndpoint(logger.Object, repo.Object);
        return (repo, logger, endpoint);
    }

    [Fact]
    public async Task HandleAsync_CallsRepository_WithExpectedParameters()
    {
        // Arrange
        const int pageNumber = 2;
        const int pageSize = 25;
        const string term = "csharp";

        var (repoMock, loggerMock, sut) = CreateSut((1, new List<Book>
        {
            new()
            {
                Identifier = Guid.NewGuid(),
                Name = "C# in Depth",
                Total = 10,
                TotalAvailable = 5
            }
        }));

        var req = new BookListRequest { PageNumber = pageNumber, PageSize = pageSize, Term = term };

        // Act: call and ignore the send-related exception from FastEndpoints
        try
        {
            await sut.HandleAsync(req, CancellationToken.None);
        }
        catch (NullReferenceException)
        {
            // ignored
        }

        // Assert
        repoMock.Verify(r => r.GetAllAsync(pageNumber, pageSize, term), Times.Once);

        // Also verify that it logged the informational message (template match is enough here)
        loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("Handling Book List Request")),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_StillCallsRepository_WhenRepositoryReturnsNullBooks()
    {
        // Arrange: repository returns (total, null)
        var (repoMock, _, sut) = CreateSut((0, (IEnumerable<Book>?)null));

        var req = new BookListRequest { PageNumber = 1, PageSize = 10, Term = null };

        // Act: call and ignore the send-related exception from FastEndpoints
        try
        {
            await sut.HandleAsync(req, CancellationToken.None);
        }
        catch (NullReferenceException)
        {
            // ignored: occurs because FastEndpoints' response sender requires HttpContext in pure unit tests
        }

        // Assert
        repoMock.Verify(r => r.GetAllAsync(1, 10, null), Times.Once);
    }
}
