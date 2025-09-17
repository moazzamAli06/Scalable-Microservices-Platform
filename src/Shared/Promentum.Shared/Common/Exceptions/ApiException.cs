using System;
using System.Globalization;

namespace Promentum.Shared.Common.Exceptions
{
    public class ApiException : Exception
    {
        public int StatusCode { get; set; } = 500;

        public ApiException() : base() { }

        public ApiException(string message) : base(message) { }

        public ApiException(string message, params object[] args)
            : base(String.Format(CultureInfo.CurrentCulture, message, args))
        {
        }

        public ApiException(int statusCode, string message) : base(message)
        {
            StatusCode = statusCode;
        }

        public ApiException(int statusCode, string message, params object[] args)
            : base(String.Format(CultureInfo.CurrentCulture, message, args))
        {
            StatusCode = statusCode;
        }
    }
}
