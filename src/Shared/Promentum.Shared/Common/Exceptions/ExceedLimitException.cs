using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.Shared.Common.Exceptions
{
    public class ExceedLimitException : Exception
    {
        public ExceedLimitException()
               : base()
        {
        }

        public ExceedLimitException(string message)
            : base(message)
        {
        }

        public ExceedLimitException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        public ExceedLimitException(string name, object key)
            : base($" \"{name}\" ({key}) has exceeded limit.")
        {
        }
    }
}
