using System;
using System.Collections.Generic;
using System.Text;

namespace Nexus.Domain.Modules.Identity.Users
{
    public enum UserStatus
    {
        PendingVerification = 1,
        Active = 2,
        Suspended = 3,
        Deactivated = 4
    }
}
