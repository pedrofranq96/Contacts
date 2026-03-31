using Contacts.Application.Abstractions;
using Contacts.Domain.Interfaces;

namespace Contacts.Application.UseCases.DeleteContact;

public sealed class DeleteContactUseCase : IUseCase<DeleteContactInput, Unit>
{
    private readonly IContactRepository _repository;

    public DeleteContactUseCase(IContactRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> ExecuteAsync(
        DeleteContactInput input,
        CancellationToken cancellationToken = default)
    {
        var contact = await _repository.GetByIdAsync(input.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Contact not found.");

        await _repository.DeleteAsync(contact, cancellationToken);

        return Unit.Value;
    }
}