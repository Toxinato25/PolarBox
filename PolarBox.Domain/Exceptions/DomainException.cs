using System;
using System.Collections.Generic;
using System.Text;

namespace PolarBox.Domain.Exceptions
{

    public enum DomainErrorType
    {
        Validation, // 400 badrequest
        Conflict, // 409 Unauthorized
        Unauthorized, // 401 
        NotFound // 404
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
