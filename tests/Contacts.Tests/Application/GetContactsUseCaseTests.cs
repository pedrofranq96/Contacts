using Contacts.Application.Abstractions;
using Contacts.Application.UseCases.GetContacts;
using Contacts.Domain.Entities;
using Contacts.Domain.Enums;
using Contacts.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace Contacts.Tests.Application;

public class GetContactsUseCaseTests
{
    [Fact]
    public async Task Should_Return_Only_Active_Contacts()
    {
        // Arrange
        var contacts = new List<Contact>
        {
            Contact.Create("Pedro", new DateOnly(1990, 1, 1), Gender.Male),
            Contact.Create("Maria", new DateOnly(1990, 1, 1), Gender.Female)
        };

        var repositoryMock = new Mock<IContactRepository>();
        repositoryMock
            .Setup(x => x.GetAllActiveAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(contacts);

        var useCase = new GetContactsUseCase(repositoryMock.Object);

        // Act
        var output = await useCase.ExecuteAsync(Unit.Value);

        // Assert
        output.Should().HaveCount(2);
    }
}