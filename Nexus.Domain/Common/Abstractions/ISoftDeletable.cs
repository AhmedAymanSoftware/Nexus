using System;
using System.Collections.Generic;
using System.Text;

namespace Nexus.Domain.Common.Abstractions
{
    public interface ISoftDeletable
    {
        bool IsDeleted { get; set; }

        DateTimeOffset? DeletedAt { get; set; }
    }
}
