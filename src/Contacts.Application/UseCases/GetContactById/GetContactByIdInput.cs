using System;
using System.Collections.Generic;
using System.Text;

namespace Contacts.Application.UseCases.GetContactById;

public sealed record GetContactByIdInput(Guid Id);
