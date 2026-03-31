using System.ComponentModel.DataAnnotations;

namespace Contacts.Application.UseCases.UpdateContact;

public sealed record UpdateContactInput
{
    public Guid Id { get; init; }

    [Required]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Formato: yyyy-MM-dd
    /// </summary>
    [Required]
    public DateOnly BirthDate { get; init; }

    /// <summary>
    /// 1 = Male | 2 = Female | 3 = NotInformed
    /// </summary>
    [Required]
    [Range(1, 3, ErrorMessage = "Gender must be 1 (Male), 2 (Female) or 3 (NotInformed).")]
    public int Gender { get; init; }
}