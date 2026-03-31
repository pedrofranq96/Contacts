using Contacts.Application.Abstractions;
using Contacts.Domain.Entities;
using Contacts.Domain.Enums;
using Contacts.Domain.Interfaces;

namespace Contacts.Application.UseCases.CreateContact;

public sealed class CreateContactUseCase : IUseCase<CreateContactInput, CreateContactOutput>
{
    private readonly IContactRepository _repository;

    public CreateContactUseCase(IContactRepository repository)
    {
        _repository = repository;
    }

    public async Task<CreateContactOutput> ExecuteAsync(
        CreateContactInput input,
        CancellationToken cancellationToken = default)
    {
        var gender = (Gender)input.Gender;

        var contact = Contact.Create(input.Name, input.BirthDate, gender);

        await _repository.AddAsync(contact, cancellationToken);

        return new CreateContactOutput(contact.Id);
    }
}