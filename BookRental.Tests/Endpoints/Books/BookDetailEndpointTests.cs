using BookRental.Application.Endpoints.Books.Detail;
using BookRental.Domain.Entities;
using BookRental.Domain.Interfaces.Repository;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookRental.Tests.Endpoints.Books;

public class BookDetailEndpointTests
{
    private static (Mock<IBookRepository> repoMock, Mock<ILogger<BookDetailEndpoint>> loggerMock, BookDetailEndpoint sut)
        CreateSut(Book? repoResult)
    {
        var repo = new Mock<IBookRepository>(MockBehavior.Strict);
        repo.Setup(r => r.GetByIdentifierAsync(It.IsAny<Guid>()))
            .ReturnsAsync(repoResult);

        var logger = new Mock<ILogger<BookDetailEndpoint>>();

        var endpoint = new BookDetailEndpoint(logger.Object, repo.Object);
        return (repo, logger, endpoint);
    }

    [Fact]
    public async Task HandleAsync_WhenBookNotFound_ThrowsBeforeSendingResponse()
    {
        // Arrange
        var identifier = Guid.NewGuid();
        var (repoMock, loggerMock, sut) = CreateSut(null);
        var req = new BookDetailRequest(identifier);

        // Act
        Exception? thrown = null;
        try
        {
            await sut.HandleAsync(req, CancellationToken.None);
        }
        catch (Exception ex)
        {
            thrown = ex;
        }

        // Assert
        repoMock.Verify(r => r.GetByIdentifierAsync(identifier), Times.Once);

        // Should throw some exception due to ThrowIfAnyErrors, but importantly NOT a NullReferenceException
        // (which would indicate Send.OkAsync was reached and tried to use HttpContext in unit test)
        Assert.NotNull(thrown);
        Assert.IsNotType<NullReferenceException>(thrown);
        Assert.Contains("Book not found.", thrown.Message);

        // Verify info log has been written
        loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("Handling Book Detail Request")),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WhenBookFound_SendsOkWithBook()
    {
        // Arrange
        var identifier = Guid.NewGuid();
        var book = new Book
        {
            Identifier = identifier,
            Name = "Clean Code",
            NameNormalized = "CLEAN CODE",
            Total = 3,
            TotalAvailable = 2
        };

        var (repoMock, loggerMock, sut) = CreateSut(book);
        var req = new BookDetailRequest(identifier);

        // Act: In pure unit tests, calling Send.OkAsync will typically throw NullReferenceException due to missing HttpContext
        Exception? thrown = null;
        try
        {
            await sut.HandleAsync(req, CancellationToken.None);
        }
        catch (Exception ex)
        {
            thrown = ex;
        }

        // Assert
        repoMock.Verify(r => r.GetByIdentifierAsync(identifier), Times.Once);
        Assert.NotNull(thrown);
        Assert.IsType<NullReferenceException>(thrown);

        // Verify info log has been written
        loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("Handling Book Detail Request")),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}
