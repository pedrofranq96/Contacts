using Contacts.Domain.Entities;

namespace Contacts.Domain.Interfaces;

public interface IContactRepository
{
    Task AddAsync(Contact contact, CancellationToken cancellationToken = default);
    Task UpdateAsync(Contact contact, CancellationToken cancellationToken = default);
    Task DeleteAsync(Contact contact, CancellationToken cancellationToken = default);

    Task<Contact?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Contact>> GetAllActiveAsync(CancellationToken cancellationToken = default);
}