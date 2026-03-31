using Contacts.Domain.Enums;
using Contacts.Domain.Exceptions;

namespace Contacts.Domain.Entities;

public class Contact
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public DateOnly BirthDate { get; private set; }
    public Gender Gender { get; private set; }
    public bool IsActive { get; private set; }

    public int Age => CalculateAge();

    private Contact() { } // EF

    private Contact(string name, DateOnly birthDate, Gender gender)
    {
        Validate(name, birthDate, gender);

        Id = Guid.NewGuid();
        Name = name;
        BirthDate = birthDate;
        Gender = gender;
        IsActive = true;
    }

    public static Contact Create(string name, DateOnly birthDate, Gender gender)
    {
        return new Contact(name, birthDate, gender);
    }

    public void Update(string name, DateOnly birthDate, Gender gender)
    {
        Validate(name, birthDate, gender);

        Name = name;
        BirthDate = birthDate;
        Gender = gender;
    }

    public void Deactivate()
    {
        if (!IsActive)
            throw new DomainException("Contact is already deactivated.");

        IsActive = false;
    }

    private void Validate(string name, DateOnly birthDate, Gender gender)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Name is required.");

        if (birthDate > DateOnly.FromDateTime(DateTime.Today))
            throw new DomainException("Birth date cannot be in the future.");

        if (!Enum.IsDefined(typeof(Gender), gender))
            throw new DomainException("Invalid gender.");

        var age = CalculateAge(birthDate);

        if (age <= 0)
            throw new DomainException("Invalid age.");

        if (age < 18)
            throw new DomainException("Contact must be at least 18 years old.");
    }

    private int CalculateAge()
    {
        return CalculateAge(BirthDate);
    }

    private int CalculateAge(DateOnly birthDate)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var age = today.Year - birthDate.Year;

        if (birthDate > today.AddYears(-age))
            age--;

        return age;
    }
}