using Contacts.Application.UseCases.DeactivateContact;
using Contacts.Domain.Entities;
using Contacts.Domain.Enums;
using Contacts.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace Contacts.Tests.Application;

public class DeactivateContactUseCaseTests
{
    [Fact]
    public async Task Should_Deactivate_Contact()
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

        var useCase = new DeactivateContactUseCase(repositoryMock.Object);

        var input = new DeactivateContactInput(contact.Id);

        // Act
        await useCase.ExecuteAsync(input);

        // Assert
        contact.IsActive.Should().BeFalse();

        repositoryMock.Verify(x =>
            x.UpdateAsync(contact, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Should_Throw_When_Contact_Not_Found()
    {
        // Arrange
        var repositoryMock = new Mock<IContactRepository>();
        repositoryMock
            .Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Contact?)null);

        var useCase = new DeactivateContactUseCase(repositoryMock.Object);

        var input = new DeactivateContactInput(Guid.NewGuid());

        // Act
        Func<Task> act = async () => await useCase.ExecuteAsync(input);

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}