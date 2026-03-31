using Contacts.Application.Abstractions;
using Contacts.Application.UseCases.CreateContact;
using Contacts.Application.UseCases.DeactivateContact;
using Contacts.Application.UseCases.DeleteContact;
using Contacts.Application.UseCases.GetContactById;
using Contacts.Application.UseCases.GetContacts;
using Contacts.Application.UseCases.UpdateContact;
using Microsoft.AspNetCore.Mvc;

namespace Contacts.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactController : ControllerBase
{
    private readonly IUseCase<CreateContactInput, CreateContactOutput> _create;
    private readonly IUseCase<UpdateContactInput, Unit> _update;
    private readonly IUseCase<DeleteContactInput, Unit> _delete;
    private readonly IUseCase<DeactivateContactInput, Unit> _deactivate;
    private readonly IUseCase<Unit, IEnumerable<GetContactsOutput>> _getAll;
    private readonly IUseCase<GetContactByIdInput, GetContactByIdOutput> _getById;

    public ContactController(
        IUseCase<CreateContactInput, CreateContactOutput> create,
        IUseCase<UpdateContactInput, Unit> update,
        IUseCase<DeleteContactInput, Unit> delete,
        IUseCase<DeactivateContactInput, Unit> deactivate,
        IUseCase<Unit, IEnumerable<GetContactsOutput>> getAll,
        IUseCase<GetContactByIdInput, GetContactByIdOutput> getById)
    {
        _create = create;
        _update = update;
        _delete = delete;
        _deactivate = deactivate;
        _getAll = getAll;
        _getById = getById;
    }

    // POST: api/contact
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateContactInput input, CancellationToken cancellationToken)
    {
        var output = await _create.ExecuteAsync(input, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = output.Id }, output);
    }

    // PUT: api/contact/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateContactInput input, CancellationToken cancellationToken)
    {
        await _update.ExecuteAsync(input with { Id = id }, cancellationToken);
        return NoContent();
    }

    // PATCH: api/contact/{id}/deactivate
    [HttpPatch("{id}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        await _deactivate.ExecuteAsync(new DeactivateContactInput(id), cancellationToken);
        return NoContent();
    }

    // DELETE: api/contact/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _delete.ExecuteAsync(new DeleteContactInput(id), cancellationToken);
        return NoContent();
    }

    // GET: api/contact
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var output = await _getAll.ExecuteAsync(Unit.Value, cancellationToken);
        return Ok(output);
    }

    // GET: api/contact/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var output = await _getById.ExecuteAsync(new GetContactByIdInput(id), cancellationToken);
        return Ok(output);
    }
}