using System;
using System.Collections.Generic;
using System.Text;

namespace Contacts.Application.UseCases.GetContactById;

public sealed record GetContactByIdOutput(
Guid Id,
string Name,
DateOnly BirthDate,
int Age,
string Gender
);
