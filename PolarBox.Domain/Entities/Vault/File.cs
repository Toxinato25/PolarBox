using System;
using System.Collections.Generic;
using System.Text;

namespace PolarBox.Domain.Entities.Vault
{
    public class File
    {
        public Guid FileId { get; private set; } = Guid.CreateVersion7();

        public Guid UserId { get; private set; }

        public string FileName { get; private set; } = default!;
    }
}
