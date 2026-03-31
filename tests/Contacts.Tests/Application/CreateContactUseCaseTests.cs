using Contacts.Application.UseCases.CreateContact;
using Contacts.Domain.Entities;
using Contacts.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace Contacts.Tests.Application;

public class CreateContactUseCaseTests
{
    [Fact]
    public async Task Should_Create_Contact()
    {
        // Arrange
        var repositoryMock = new Mock<IContactRepository>();

        var useCase = new CreateContactUseCase(repositoryMock.Object);

        var input = new CreateContactInput
        {
            Name = "Pedro",
            BirthDate = new DateOnly(1990, 1, 1),
            Gender = 1
        };

        // Act
        var output = await useCase.ExecuteAsync(input);

        // Assert
        output.Id.Should().NotBe(Guid.Empty);

        repositoryMock.Verify(x =>
            x.AddAsync(It.IsAny<Contact>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}