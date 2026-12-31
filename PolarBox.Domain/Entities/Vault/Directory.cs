using PolarBox.Domain.Entities.Identity;
using PolarBox.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace PolarBox.Domain.Entities.Vault
{
    public class Directory
    {

        public Guid DirectoryId { get; private set; } = Guid.CreateVersion7();

        public Guid UserId { get; private set; }

        public string DirectoryName { get; private set; } = default!;

        public DateTime CreatedAt { get; private set; }

        private Directory() { }

        public Directory Create(Guid userId, string name)
        {
            ValidateDirectory(userId, name);

            return new Directory
            {
                UserId = userId,
                CarpetaName = name,
                CreatedAt = DateTime.UtcNow
            };
        }

        public void RenameDirectory(string name)
        {
            ValidateDirectory(name);

            CarpetaName = name;
            
        }

        internal void ValidateDirectory(Guid userId, string name)
        {
            if (string.IsNullOrEmpty(name))
                throw new DomainException(DomainErrorType.Validation, "El nombre no puede estar vacio");

            if (userId == Guid.Empty)
                throw new DomainException(DomainErrorType.Validation, "El id del usuario es obligatorio");

            if (name.Trim().Length <= 1)
                throw new DomainException(DomainErrorType.Validation, "El nombre tiene que tener mas de un caracter");
        }

        internal void ValidateDirectory(string name)
        {
            if (string.IsNullOrEmpty(name))
                throw new DomainException(DomainErrorType.Validation, "El nombre no puede estar vacio");

            if (name.Trim().Length <= 1)
                throw new DomainException(DomainErrorType.Validation, "El nombre tiene que tener mas de un caracter");
        }

    }
}
