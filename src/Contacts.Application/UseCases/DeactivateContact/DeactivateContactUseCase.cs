using Contacts.Application.Abstractions;
using Contacts.Domain.Interfaces;

namespace Contacts.Application.UseCases.DeactivateContact;

public sealed class DeactivateContactUseCase : IUseCase<DeactivateContactInput, Unit>
{
    private readonly IContactRepository _repository;

    public DeactivateContactUseCase(IContactRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> ExecuteAsync(
        DeactivateContactInput input,
        CancellationToken cancellationToken = default)
    {
        var contact = await _repository.GetByIdAsync(input.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Contact not found.");

        contact.Deactivate();

        await _repository.UpdateAsync(contact, cancellationToken);

        return Unit.Value;
    }
}