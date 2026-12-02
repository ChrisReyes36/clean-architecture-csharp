using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Exceptions
{
    public class BadRequestException(string message): ApplicationException(message)
    {
    }
}
