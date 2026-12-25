using Nexus.Domain.Common.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexus.Domain.Modules.Identity.Users.Events;
public sealed record UserStatusChangedDomainEvent(
    Guid UserId,
    UserStatus PreviousStatus,
    UserStatus NewStatus,
    string Reason,
    DateTime OccurredOnUtc) : DomainEvent;
