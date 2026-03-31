using Contacts.Application.Abstractions;
using Contacts.Domain.Enums;
using Contacts.Domain.Interfaces;

namespace Contacts.Application.UseCases.UpdateContact;

public sealed class UpdateContactUseCase : IUseCase<UpdateContactInput, Unit>
{
    private readonly IContactRepository _repository;

    public UpdateContactUseCase(IContactRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> ExecuteAsync(
        UpdateContactInput input,
        CancellationToken cancellationToken = default)
    {
        var contact = await _repository.GetByIdAsync(input.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Contact not found.");

        var gender = (Gender)input.Gender;

        contact.Update(input.Name, input.BirthDate, gender);

        await _repository.UpdateAsync(contact, cancellationToken);

        return Unit.Value;
    }
}