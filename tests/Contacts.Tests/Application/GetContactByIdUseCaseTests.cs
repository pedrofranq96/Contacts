using Contacts.Application.UseCases.GetContactById;
using Contacts.Domain.Entities;
using Contacts.Domain.Enums;
using Contacts.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace Contacts.Tests.Application;

public class GetContactByIdUseCaseTests
{
    [Fact]
    public async Task Should_Return_Contact()
    {
        // Arrange
        var contact = Contact.Create(
            "Pedro",
            new DateOnly(1990, 1, 1),
            Gender.Male
        );

        var repositoryMock = new Mock<IContactRepository>();
        repositoryMock
            .Setup(x => x.GetByIdAsync(contact.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(contact);

        var useCase = new GetContactByIdUseCase(repositoryMock.Object);

        var input = new GetContactByIdInput(contact.Id);

        // Act
        var output = await useCase.ExecuteAsync(input);

        // Assert
        output.Should().NotBeNull();
        output.Name.Should().Be("Pedro");
    }

    [Fact]
    public async Task Should_Throw_When_Not_Found()
    {
        // Arrange
        var repositoryMock = new Mock<IContactRepository>();
        repositoryMock
            .Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Contact?)null);

        var useCase = new GetContactByIdUseCase(repositoryMock.Object);

        var input = new GetContactByIdInput(Guid.NewGuid());

        // Act
        Func<Task> act = async () => await useCase.ExecuteAsync(input);

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task Should_Throw_When_Contact_Is_Inactive()
    {
        // Arrange
        var contact = Contact.Create(
            "Pedro",
            new DateOnly(1990, 1, 1),
            Gender.Male
        );

        contact.Deactivate();

        var repositoryMock = new Mock<IContactRepository>();
        repositoryMock
            .Setup(x => x.GetByIdAsync(contact.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(contact);

        var useCase = new GetContactByIdUseCase(repositoryMock.Object);

        var input = new GetContactByIdInput(contact.Id);

        // Act
        Func<Task> act = async () => await useCase.ExecuteAsync(input);

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}