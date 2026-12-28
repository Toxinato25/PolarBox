using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using PolarBox.Domain.Exceptions;

namespace PolarBox.Domain.Value_Objects.Identity
{
    public class Email
    {
        public string Value { get; private set; }

        private Email(string Value)
        {
            this.Value = Value;
        }

        public static Email Create(string value)
        {
            ValidateEmail(value);

            return new Email(value);
        }

        internal static void ValidateEmail(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException(DomainErrorType.Validation, "El correo es obligatorio.", nameof(value));

            var normalizado = value.Trim().ToLowerInvariant();

            if (normalizado.Length > 254)
                throw new DomainException(DomainErrorType.Validation, "El correo excede la longitud maxima.", nameof(value));

            var arroba = normalizado.IndexOf('@');
            if (arroba <= 0 || arroba != normalizado.LastIndexOf('@') || arroba == normalizado.Length - 1)
                throw new DomainException(DomainErrorType.Validation, "El formato del correo no es valido", nameof(value));

            var dominio = normalizado[(arroba + 1)..];
            if (!dominio.Contains('.', StringComparison.Ordinal) || dominio.StartsWith('.') || dominio.EndsWith('.'))
                throw new DomainException(DomainErrorType.Validation, "El formato del correo no es valido", nameof(value));
        }

    }
}
