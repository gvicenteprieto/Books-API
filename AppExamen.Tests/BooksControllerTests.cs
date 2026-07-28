using AppExamen.Abstractions.Interfaces;
using AppExamen.Abstractions.Models;
using AppExamen.Backend.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace AppExamen.Tests
{
    public class BooksControllerTests
    {
        [Fact]
        public async Task SearchBookByTitle_ConCriteriaABC_ReturnsNotFound()
        {
            // Arrange
            var mockRepo = new Mock<IBookRepository>();
            var mockService = new Mock<IBookService>();
            mockRepo.Setup(r => r.SearchBookByTitleAsync("ABC")).ReturnsAsync(new List<BookDTO>());

            var controller = new BooksController(mockRepo.Object, mockService.Object);

            // Act
            var result = await controller.SearchBookByTitle("ABC");

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal(404, notFoundResult.StatusCode);
        }

        [Fact]
        public async Task SearchBookByTitle_ConCriteriaArgentina_ReturnsOkWithMultipleResults()
        {
            // Arrange
            var mockRepo = new Mock<IBookRepository>();
            var mockService = new Mock<IBookService>();
            var books = new List<BookDTO>
            {
                new() { Id = "1", Title = "Argentina 1" },
                new() { Id = "2", Title = "Argentina 2" },
                new() { Id = "3", Title = "Argentina 3" }
            };
            mockRepo.Setup(r => r.SearchBookByTitleAsync("Argentina")).ReturnsAsync(books);

            var controller = new BooksController(mockRepo.Object, mockService.Object);

            // Act
            var result = await controller.SearchBookByTitle("Argentina");

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedBooks = Assert.IsType<List<BookDTO>>(okResult.Value);
            Assert.Equal(3, returnedBooks.Count);
            Assert.Equal(200, okResult.StatusCode);
        }

        [Fact]
        public async Task GetAllBooks_CuandoNoHayLibros_ReturnsNotFound()
        {
            // Arrange
            var mockRepo = new Mock<IBookRepository>();
            var mockService = new Mock<IBookService>();
            mockRepo.Setup(r => r.GetAllBooksAsync()).ReturnsAsync(new List<BookDTO>());

            var controller = new BooksController(mockRepo.Object, mockService.Object);

            // Act
            var result = await controller.GetAllBooks();

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal(404, notFoundResult.StatusCode);
        }

        [Fact]
        public async Task GetAllBooks_CuandoHayLibros_ReturnsOk()
        {
            // Arrange
            var mockRepo = new Mock<IBookRepository>();
            var mockService = new Mock<IBookService>();
            var books = new List<BookDTO>
            {
                new() { Id = "1", Title = "Libro 1" },
                new() { Id = "2", Title = "Libro 2" }
            };
            mockRepo.Setup(r => r.GetAllBooksAsync()).ReturnsAsync(books);

            var controller = new BooksController(mockRepo.Object, mockService.Object);

            // Act
            var result = await controller.GetAllBooks();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedBooks = Assert.IsType<List<BookDTO>>(okResult.Value);
            Assert.Equal(2, returnedBooks.Count);
            Assert.Equal(200, okResult.StatusCode);
        }

        [Fact]
        public async Task GetNonDeletedBooks_CuandoNoHayLibros_ReturnsBadRequest()
        {
            // Arrange
            var mockRepo = new Mock<IBookRepository>();
            var mockService = new Mock<IBookService>();
            mockRepo.Setup(r => r.GetNonDeletedBooksAsync()).ReturnsAsync(new List<BookDTO>());

            var controller = new BooksController(mockRepo.Object, mockService.Object);

            // Act
            var result = await controller.GetNonDeletedBooks();

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(400, badRequestResult.StatusCode);
        }
    }
}