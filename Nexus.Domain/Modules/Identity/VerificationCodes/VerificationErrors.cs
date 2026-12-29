using Nexus.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexus.Domain.Modules.Identity.VerificationCodes
{
    public static class VerificationErrors
    {
        public static readonly Error InvalidUser =
        new("Verification.InvalidUser", "User ID is required.");

        public static readonly Error InvalidTarget =
            new("Verification.InvalidTarget", "Verification target is required.");

        public static readonly Error PurposeMismatch =
        new("Verification.PurposeMismatch", "Verification target does not match the requested purpose.");

        public static readonly Error InvalidCodeHash =
            new("Verification.InvalidCodeHash", "Verification code hash is required.");

        public static readonly Error InvalidExpiration =
            new("Verification.InvalidExpiration", "Expiration time must be in the future.");

        public static readonly Error AlreadyVerified =
            new("Verification.AlreadyVerified", "Verification code has already been used.");

        public static readonly Error Revoked =
            new("Verification.Revoked", "Verification code has been revoked.");

        public static readonly Error Expired =
            new("Verification.Expired", "Verification code has expired.");

        public static readonly Error MaxAttemptsReached =
            new("Verification.MaxAttemptsReached", "Maximum verification attempts exceeded.");

        public static readonly Error CodeMismatch =
            new("Verification.CodeMismatch", "Verification code is invalid.");

        public static readonly Error InvalidMaxAttempts =
            new("Verification.InvalidMaxAttempts", "Max attempts must be greater than zero.");

        public static readonly Error InvlaidPurpose =
            new("Verification.InvalidPurpose", "Undefined purpose for verification.");

        public static readonly Error InvalidTargetType =
            new("Verification.InvalidTargetType", "Unsupported verification target type.");
    }
}
