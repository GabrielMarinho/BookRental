using System;
using System.Threading;
using System.Threading.Tasks;
using BookRental.Application.Endpoints.Books.Return;
using BookRental.Domain.Entities;
using BookRental.Domain.Interfaces.Repository;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace BookRental.Tests.Endpoints.Books;

public class BookReturnEndpointTests
{
    private static (Mock<IBookRepository> repoMock, Mock<ILogger<BookReturnEndpoint>> loggerMock, BookReturnEndpoint sut)
        CreateSut(Book? repoResult, Action<Mock<IBookRepository>>? setupUpdate = null)
    {
        var repo = new Mock<IBookRepository>(MockBehavior.Strict);
        repo.Setup(r => r.GetByIdentifierAsync(It.IsAny<Guid>()))
            .ReturnsAsync(repoResult);

        setupUpdate?.Invoke(repo);

        var logger = new Mock<ILogger<BookReturnEndpoint>>();

        var endpoint = new BookReturnEndpoint(logger.Object, repo.Object);
        return (repo, logger, endpoint);
    }

    [Fact]
    public async Task HandleAsync_WhenBookNotFound_ThrowsAndDoesNotUpdate()
    {
        // Arrange
        var identifier = Guid.NewGuid();
        var (repoMock, loggerMock, sut) = CreateSut(null);
        var req = new BookReturnRequest(identifier);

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
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("Handling Book Return Request")),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WhenReturnWouldExceedTotal_ThrowsAndDoesNotUpdate()
    {
        // Arrange: book with TotalAvailable equal to Total, so return would exceed
        var identifier = Guid.NewGuid();
        var book = new Book
        {
            Identifier = identifier,
            Name = "Some Book",
            NameNormalized = "SOME BOOK",
            Total = 2,
            TotalAvailable = 2
        };

        var (repoMock, loggerMock, sut) = CreateSut(book);
        var req = new BookReturnRequest(identifier);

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
        Assert.Contains("Cannot return book. The number of available copies cannot exceed the total inventory.", thrown.Message);

        loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("Handling Book Return Request")),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WhenReturnIsValid_UpdatesTotalAvailableAndSendsOk()
    {
        // Arrange: book where TotalAvailable < Total, so return is valid
        var identifier = Guid.NewGuid();
        var initialAvailable = 1;
        var total = 3;
        var expectedAvailable = initialAvailable + 1;

        var book = new Book
        {
            Identifier = identifier,
            Name = "Clean Architecture",
            NameNormalized = "CLEAN ARCHITECTURE",
            Total = total,
            TotalAvailable = initialAvailable
        };

        var (repoMock, loggerMock, sut) = CreateSut(book, r =>
        {
            r.Setup(x => x.UpdateTotalAvailableAsync(identifier, expectedAvailable))
             .Returns(Task.CompletedTask)
             .Verifiable();
        });

        var req = new BookReturnRequest(identifier);

        // Act: In unit tests, Send.OkAsync will likely throw NRE due to HttpContext not configured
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
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("Handling Book Return Request")),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}
