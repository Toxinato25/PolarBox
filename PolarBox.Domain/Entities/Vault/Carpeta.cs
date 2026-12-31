using PolarBox.Domain.Entities.Identity;
using PolarBox.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace PolarBox.Domain.Entities.Vault
{
    public class Carpeta
    {

        public Guid CarpetaId { get; private set; } = Guid.CreateVersion7();

        public Guid UserId { get; private set; }

        public string CarpetaName { get; private set; } = default!;

        public DateTime CreatedAt { get; private set; }

        private Carpeta() { }

        public Carpeta Create(Guid userId, string name)
        {
            ValidateCarpeta(userId, name);

            return new Carpeta
            {
                UserId = userId,
                CarpetaName = name,
                CreatedAt = DateTime.UtcNow
            };
        }

        public void RenameCarpeta(string name)
        {
            ValidateCarpeta(name);

            CarpetaName = name;
            
        }

        internal void ValidateCarpeta(Guid userId, string name)
        {
            if (string.IsNullOrEmpty(name))
                throw new DomainException(DomainErrorType.Validation, "El nombre no puede estar vacio");

            if (userId == Guid.Empty)
                throw new DomainException(DomainErrorType.Validation, "El id del usuario es obligatorio");

            if (name.Trim().Length <= 1)
                throw new DomainException(DomainErrorType.Validation, "El nombre tiene que tener mas de un caracter");
        }

        internal void ValidateCarpeta(string name)
        {
            if (string.IsNullOrEmpty(name))
                throw new DomainException(DomainErrorType.Validation, "El nombre no puede estar vacio");

            if (name.Trim().Length <= 1)
                throw new DomainException(DomainErrorType.Validation, "El nombre tiene que tener mas de un caracter");
        }

    }
}
