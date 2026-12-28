using PolarBox.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace PolarBox.Domain.Value_Objects.Identity
{
    public class Password
    {
        public string Value { get; private set; } 

        private Password(string value)
        {
            Value = value;
        }


        // la idea es primero crearla y despues hashearla
        public static Password Create(string value)
        {
            ValidatePassword(value);

            return new Password(value);
        }

        internal static void ValidatePassword(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException(DomainErrorType.Validation, "La password es obligatoria");

            if (value.Length < 8)
                throw new DomainException(DomainErrorType.Validation, "La password no puede ser menor a 8");
        }
    }
}
