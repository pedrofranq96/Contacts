using System;
using System.Collections.Generic;
using System.Text;

namespace Contacts.Application.UseCases.DeleteContact;

public sealed record DeleteContactInput(Guid Id);
