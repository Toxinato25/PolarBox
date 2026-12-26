using System;
using System.Collections.Generic;
using System.Text;

namespace PolarBox.Domain.Exceptions
{

    public enum DomainErrorType
    {
        Validation,
        Conflict,
        Unauthorized,
        NotFound
    }
    public sealed class DomainException : Exception
    {
        public DomainErrorType ErrorType { get; }

        public string ErrorCode { get; }
        public DomainException(DomainErrorType errorType, string mensaje, string errorCode = "domain_error") : base(mensaje)
        {
            ErrorCode = errorCode;
            ErrorType = errorType;
        }
    }
}
