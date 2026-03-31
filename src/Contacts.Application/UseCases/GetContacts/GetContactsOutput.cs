using System;
using System.Collections.Generic;
using System.Text;

namespace Contacts.Application.UseCases.GetContacts;

public sealed record GetContactsOutput(
Guid Id,
string Name,
DateOnly BirthDate,
int Age,
string Gender
);
