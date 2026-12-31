using PolarBox.Domain.Entities.Identity;
using PolarBox.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace PolarBox.Domain.Entities.Vault
{
    public class File
    {

        public Guid FileId { get; private set; } = Guid.CreateVersion7();

        public Guid UserId { get; private set; }

        public string CarpetaName { get; private set; } = default!;

        public DateTime CreatedAt { get; private set; }

        private File() { }

        public File Create(Guid userId, string name)
        {
            ValidateFile(userId, name);

            return new File
            {
                UserId = userId,
                CarpetaName = name,
                CreatedAt = DateTime.UtcNow
            };
        }

        public void RenameFile(string name)
        {
            ValidateFile(name);

            CarpetaName = name;
            
        }

        internal void ValidateFile(Guid userId, string name)
        {
            if (string.IsNullOrEmpty(name))
                throw new DomainException(DomainErrorType.Validation, "El nombre no puede estar vacio");

            if (userId == Guid.Empty)
                throw new DomainException(DomainErrorType.Validation, "El id del usuario es obligatorio");

            if (name.Trim().Length <= 1)
                throw new DomainException(DomainErrorType.Validation, "El nombre tiene que tener mas de un caracter");
        }

        internal void ValidateFile(string name)
        {
            if (string.IsNullOrEmpty(name))
                throw new DomainException(DomainErrorType.Validation, "El nombre no puede estar vacio");

            if (name.Trim().Length <= 1)
                throw new DomainException(DomainErrorType.Validation, "El nombre tiene que tener mas de un caracter");
        }

    }
}
