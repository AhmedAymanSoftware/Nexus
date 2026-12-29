using System;
using System.Collections.Generic;
using System.Text;

namespace Nexus.Domain.Modules.Identity.VerificationCodes
{
    public enum VerificationStatus
    {
        Pending = 1,
        Verified = 2,
        Expired = 3,
        Locked = 4,
        Revoked = 5
    }
}
