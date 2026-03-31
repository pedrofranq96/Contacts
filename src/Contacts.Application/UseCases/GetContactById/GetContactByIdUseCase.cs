using Contacts.Application.Abstractions;
using Contacts.Domain.Interfaces;

namespace Contacts.Application.UseCases.GetContactById;

public sealed class GetContactByIdUseCase : IUseCase<GetContactByIdInput, GetContactByIdOutput>
{
    private readonly IContactRepository _repository;

    public GetContactByIdUseCase(IContactRepository repository)
    {
        _repository = repository;
    }

    public async Task<GetContactByIdOutput> ExecuteAsync(
        GetContactByIdInput input,
        CancellationToken cancellationToken = default)
    {
        var contact = await _repository.GetByIdAsync(input.Id, cancellationToken);

        if (contact is null || !contact.IsActive)
            throw new KeyNotFoundException("Contact not found.");

        return new GetContactByIdOutput(
            contact.Id,
            contact.Name,
            contact.BirthDate,
            contact.Age,
            contact.Gender.ToString()
        );
    }
}