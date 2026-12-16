using Nexus.Domain.Common.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexus.Domain.Common.Events;

public abstract record DomainEvent : IDomainEvent
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public DateTimeOffset OccurredOn { get; init; }
        = DateTimeOffset.UtcNow;
}
