using PolarBox.Domain.Exceptions;
using PolarBox.Domain.Value_Objects.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace PolarBox.Domain.Entities.Identity
{
    public class User 
    {

        public Guid UserId { get; private set; } = Guid.CreateVersion7();

        public string Name { get; private set; } = default!;

        public Email UserEmail { get; private set; } = default!;

        public Password UserPassword { get; private set; } = default!;

        public bool EmailVerified { get; private set; } = false;

        public DateOnly AccountCreation { get; private set; } = DateOnly.FromDateTime(DateTime.Now);

        private User() { }

        public static User Create(string name, Email userEmail, Password userPassword)
        {
            ValidateName(name);

            return new User
            {
                Name = name,
                UserEmail = userEmail,
                UserPassword = userPassword
            };
        }

        internal static void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException(DomainErrorType.Validation, "El nombre es obligatorio");

            if (name.Trim().Length < 2)
                throw new DomainException(DomainErrorType.Validation, "El nombre tiene que tener mas de 2 caracteres");
        }
    }
}
