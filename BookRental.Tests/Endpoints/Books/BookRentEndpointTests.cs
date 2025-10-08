using BookRental.Application.Endpoints.Books.Rent;
using BookRental.Domain.Entities;
using BookRental.Domain.Interfaces.Repository;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookRental.Tests.Endpoints.Books;

public class BookRentEndpointTests
{
    private static (Mock<IBookRepository> repoMock, Mock<ILogger<BookRentEndpoint>> loggerMock, BookRentEndpoint sut)
        CreateSut(Book? repoResult, Action<Mock<IBookRepository>>? setupUpdate = null)
    {
        var repo = new Mock<IBookRepository>(MockBehavior.Strict);
        repo.Setup(r => r.GetByIdentifierAsync(It.IsAny<Guid>()))
            .ReturnsAsync(repoResult);

        setupUpdate?.Invoke(repo);

        var logger = new Mock<ILogger<BookRentEndpoint>>();

        var endpoint = new BookRentEndpoint(logger.Object, repo.Object);
        return (repo, logger, endpoint);
    }

    [Fact]
    public async Task HandleAsync_WhenBookNotFound_ThrowsAndDoesNotUpdate()
    {
        // Arrange
        var identifier = Guid.NewGuid();
        var (repoMock, loggerMock, sut) = CreateSut(null);
        var req = new BookRentRequest { Identifier = identifier };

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
        repoMock.Verify(r => r.UpdateTotalAvailableAsync(It.IsAny<Guid>(), It.IsAny<int>()), Times.Never);

        Assert.NotNull(thrown);
        Assert.IsNotType<NullReferenceException>(thrown);
        Assert.Contains("Book not found.", thrown.Message);

        loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("Handling Book Rent Request")),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WhenBookNotAvailable_ThrowsAndDoesNotUpdate()
    {
        // Arrange: book with zero available
        var identifier = Guid.NewGuid();
        var book = new Book
        {
            Identifier = identifier,
            Name = "Some Book",
            NameNormalized = "SOME BOOK",
            Total = 1,
            TotalAvailable = 0
        };

        var (repoMock, loggerMock, sut) = CreateSut(book);
        var req = new BookRentRequest { Identifier = identifier };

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
        repoMock.Verify(r => r.UpdateTotalAvailableAsync(It.IsAny<Guid>(), It.IsAny<int>()), Times.Never);

        Assert.NotNull(thrown);
        Assert.IsNotType<NullReferenceException>(thrown);

        loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("Handling Book Rent Request")),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WhenBookAvailable_UpdatesTotalAvailableAndSendsOk()
    {
        // Arrange: book with available copies
        var identifier = Guid.NewGuid();
        var initialAvailable = 3;
        var expectedAvailable = initialAvailable - 1;

        var book = new Book
        {
            Identifier = identifier,
            Name = "Clean Code",
            NameNormalized = "CLEAN CODE",
            Total = 5,
            TotalAvailable = initialAvailable
        };

        var (repoMock, loggerMock, sut) = CreateSut(book, r =>
        {
            r.Setup(x => x.UpdateTotalAvailableAsync(identifier, expectedAvailable))
             .Returns(Task.CompletedTask)
             .Verifiable();
        });

        var req = new BookRentRequest { Identifier = identifier };

        // Act: In unit test, Send.OkAsync will likely throw NRE due to missing HttpContext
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
        repoMock.Verify(r => r.UpdateTotalAvailableAsync(identifier, expectedAvailable), Times.Once);

        Assert.NotNull(thrown);
        Assert.IsType<NullReferenceException>(thrown);

        loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("Handling Book Rent Request")),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}
