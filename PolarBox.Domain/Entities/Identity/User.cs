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
    }
}
