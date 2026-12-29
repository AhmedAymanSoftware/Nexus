using System;
using System.Collections.Generic;
using System.Text;

namespace Nexus.Domain.Modules.Identity.VerificationCodes
{
    public enum VerificationPurpose
    {
        EmailConfirmation = 1,
        PhoneConfirmation = 2,
        PasswordReset = 3,
        TwoFactorLogin = 4
    }
}
