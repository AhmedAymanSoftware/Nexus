using System;
using System.Collections.Generic;
using System.Text;

namespace Nexus.Domain.Common.Abstractions
{
    public interface ISoftDeletable
    {
       public bool IsDeleted { get;}

       public DateTimeOffset? DeletedAtUtc { get; }
    }
}
