using PolarBox.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace PolarBox.Domain.Entities.Identity
{
    public class RefreshToken
    {
        public Guid RefreshTokenId { get; private set; } = Guid.CreateVersion7();

        public Guid UserId { get; private set; }

        public string Token { get; private set; } = default!;


        /*
            No le pongo valores default a CreateAt y ExpiresAt,
            para poder hacer tests mas faciles
        */
        public DateTime CreateAt { get; private set; }

        public DateTime ExpiresAt { get; private set; }

        public DateTime? RevokedAt { get; private set; }


        private RefreshToken() { }
        
        public static RefreshToken CreatedToken(Guid userId, string token, DateTime expiresAt)
        {
            ValidateToken(userId, token, expiresAt);

            DateTime utcNow = DateTime.UtcNow;

            return new RefreshToken()
            {
                UserId = userId,
                Token = token,
                CreateAt = utcNow,
                ExpiresAt = expiresAt,
                RevokedAt = null
            };
        }

        public bool IsActive(DateTime nowUtc)
        {
            if (RevokedAt is not null || ExpiresAt <= nowUtc)
                return false;

            return true;
        }

        public void Revoke()
        {
           
            RevokedAt = DateTime.UtcNow;

        }

        internal static void ValidateToken(Guid userId, string token, DateTime expiresAt)
        {
            if (userId == Guid.Empty)
                throw new DomainException(DomainErrorType.Validation, "El userId no puede estar vacio");

            if (expiresAt <= DateTime.UtcNow)
                throw new DomainException(DomainErrorType.Validation, "La expiracion tiene que ser futura");

            if (string.IsNullOrWhiteSpace(token))
                throw new DomainException(DomainErrorType.Validation, "El Token no pude estar vacio");

        }

        
        

        
    }
}
