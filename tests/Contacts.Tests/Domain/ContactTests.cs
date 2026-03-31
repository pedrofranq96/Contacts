using Contacts.Domain.Entities;
using Contacts.Domain.Enums;
using Contacts.Domain.Exceptions;
using FluentAssertions;

namespace Contacts.Tests.Domain;

public class ContactTests
{

    [Fact]
    public void Should_Create_Valid_Contact()
    {
        var contact = Contact.Create("Pedro", new DateOnly(1990, 1, 1), Gender.Male);

        contact.Should().NotBeNull();
        contact.IsActive.Should().BeTrue();
        contact.Name.Should().Be("Pedro");
    }

    [Fact]
    public void Should_Calculate_Age_At_Runtime()
    {
        var birthDate = new DateOnly(1990, 1, 1);
        var contact = Contact.Create("Pedro", birthDate, Gender.Male);

        contact.Age.Should().BeGreaterThan(0);
    }

    [Fact]
    public void Should_Deactivate_Contact()
    {
        var contact = Contact.Create("Pedro", new DateOnly(1990, 1, 1), Gender.Male);

        contact.Deactivate();

        contact.IsActive.Should().BeFalse();
    }

    [Fact]
    public void Should_Update_Contact()
    {
        var contact = Contact.Create("Pedro", new DateOnly(1990, 1, 1), Gender.Male);

        contact.Update("Maria", new DateOnly(1995, 5, 10), Gender.Female);

        contact.Name.Should().Be("Maria");
        contact.Gender.Should().Be(Gender.Female);
    }


    [Fact]
    public void Should_Throw_When_Name_Is_Empty()
    {
        Action act = () => Contact.Create("", new DateOnly(1990, 1, 1), Gender.Male);

        act.Should().Throw<DomainException>()
            .WithMessage("Name is required.");
    }

    [Fact]
    public void Should_Throw_When_Name_Is_Whitespace()
    {
        Action act = () => Contact.Create("   ", new DateOnly(1990, 1, 1), Gender.Male);

        act.Should().Throw<DomainException>()
            .WithMessage("Name is required.");
    }

    [Fact]
    public void Should_Throw_When_Under_18()
    {
        var birthDate = DateOnly.FromDateTime(DateTime.Today).AddYears(-10);

        Action act = () => Contact.Create("Pedro", birthDate, Gender.Male);

        act.Should().Throw<DomainException>()
            .WithMessage("Contact must be at least 18 years old.");
    }

    [Fact]
    public void Should_Throw_When_BirthDate_Is_Today()
    {
        var birthDate = DateOnly.FromDateTime(DateTime.Today);

        Action act = () => Contact.Create("Pedro", birthDate, Gender.Male);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Should_Throw_When_BirthDate_Is_In_The_Future()
    {
        var birthDate = DateOnly.FromDateTime(DateTime.Today).AddDays(1);

        Action act = () => Contact.Create("Pedro", birthDate, Gender.Male);

        act.Should().Throw<DomainException>()
            .WithMessage("Birth date cannot be in the future.");
    }

    [Fact]
    public void Should_Throw_When_Deactivating_Already_Inactive_Contact()
    {
        var contact = Contact.Create("Pedro", new DateOnly(1990, 1, 1), Gender.Male);
        contact.Deactivate();

        Action act = () => contact.Deactivate();

        act.Should().Throw<DomainException>()
            .WithMessage("Contact is already deactivated.");
    }
}