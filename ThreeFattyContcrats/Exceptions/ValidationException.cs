using System;
using System.Collections.Generic;
using System.Text;

namespace ThreeFatMenContracts.Exceptions
{
    public class ValidationException(string message) : Exception(message)
    {
    }
}
