using FluentAssertions;
using Moq;
using OpenLibrary.Application.DTOs;
using OpenLibrary.Application.Interfaces;
using OpenLibrary.Application.Services;
using OpenLibrary.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenLibrary.UnitTests
{
    public class BookServiceTests
    {
        [Fact]
        public async Task CreateAsync_WhenIsbnInvalid_ShouldThrowDomainException()
        {
            // Arrange
            var bookRepo = new Mock<IBookRepository>();
            var authorRepo = new Mock<IAuthorRepository>();
            var isbnValidator = new Mock<IIsbnValidator>();
            var openClient = new Mock<IOpenLibraryClient>();

            isbnValidator.Setup(x => x.IsValidAsync(It.IsAny<string>()))
                         .ReturnsAsync(false);

            var service = new BookService(bookRepo.Object, authorRepo.Object, isbnValidator.Object, openClient.Object);

            var req = new CreateBookRequest
            {
                Isbn = "123",
                Title = "Test",
                PublicationYear = 2000,
                AuthorName = "Autor"
            };

            // Act
            var act = async () => await service.CreateAsync(req);

            // Assert
            await act.Should().ThrowAsync<DomainException>()
                     .WithMessage("*ISBN inválido*");
        }
    }
}
