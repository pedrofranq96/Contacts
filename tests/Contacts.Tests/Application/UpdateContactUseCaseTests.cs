using Contacts.Application.UseCases.UpdateContact;
using Contacts.Domain.Entities;
using Contacts.Domain.Enums;
using Contacts.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace Contacts.Tests.Application;

public class UpdateContactUseCaseTests
{
    [Fact]
    public async Task Should_Update_Contact()
    {
        // Arrange
        var contact = Contact.Create(
            "Old Name",
            new DateOnly(1990, 1, 1),
            Gender.Male
        );

        var repositoryMock = new Mock<IContactRepository>();
        repositoryMock
            .Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(contact);

        var useCase = new UpdateContactUseCase(repositoryMock.Object);

        var input = new UpdateContactInput
        {
            Id = contact.Id,
            Name = "New Name",
            BirthDate = new DateOnly(1990, 1, 1),
            Gender = 2
        };

        // Act
        await useCase.ExecuteAsync(input);

        // Assert
        contact.Name.Should().Be("New Name");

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

        var useCase = new UpdateContactUseCase(repositoryMock.Object);

        var input = new UpdateContactInput
        {
            Id = Guid.NewGuid(),
            Name = "New Name",
            BirthDate = new DateOnly(1990, 1, 1),
            Gender = 2
        };

        // Act
        Func<Task> act = async () => await useCase.ExecuteAsync(input);

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}