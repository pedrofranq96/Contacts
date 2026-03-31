using Contacts.Application.Abstractions;
using Contacts.Domain.Interfaces;

namespace Contacts.Application.UseCases.GetContacts;

public sealed class GetContactsUseCase : IUseCase<Unit, IEnumerable<GetContactsOutput>>
{
    private readonly IContactRepository _repository;

    public GetContactsUseCase(IContactRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<GetContactsOutput>> ExecuteAsync(
        Unit input,
        CancellationToken cancellationToken = default)
    {
        var contacts = await _repository.GetAllActiveAsync(cancellationToken);

        return contacts.Select(c => new GetContactsOutput(
            c.Id,
            c.Name,
            c.BirthDate,
            c.Age,
            c.Gender.ToString()
        ));
    }
}