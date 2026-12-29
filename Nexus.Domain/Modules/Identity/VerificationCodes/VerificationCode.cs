using Nexus.Domain.Common.Entities;
using Nexus.Domain.Common.Results;
using Nexus.Domain.Modules.Identity.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexus.Domain.Modules.Identity.VerificationCodes
{
    public sealed class VerificationCode : Entity<Guid>
    {
        public Guid UserId { get; private set; }
        public VerificationTargetType TargetType { get; private set; }
        public string Target { get; private set; } = string.Empty; // Normalized email or E.164 phone
        public string CodeHash { get; private set; } = string.Empty;
        public VerificationPurpose Purpose { get; private set; }
        public VerificationStatus Status { get; private set; }
        public int AttemptCount { get; private set; }
        public int MaxAttempts { get; private set; }
        public DateTime CreatedAtUtc { get; private set; }
        public DateTime ExpiresAtUtc { get; private set; }
        public DateTime? VerifiedAtUtc { get; private set; }

        private VerificationCode() { } // EF Core materialization

        private VerificationCode(
            Guid id,
            Guid userId,
            VerificationTargetType targetType,
            string target,
            string codeHash,
            VerificationPurpose purpose,
            int maxAttempts,
            DateTime createdAtUtc,
            DateTime expiresAtUtc) : base(id)
        {
            UserId = userId;
            TargetType = targetType;
            Target = target;
            CodeHash = codeHash;
            Purpose = purpose;
            Status = VerificationStatus.Pending;
            AttemptCount = 0;
            MaxAttempts = maxAttempts;
            CreatedAtUtc = createdAtUtc;
            ExpiresAtUtc = expiresAtUtc;
        }

        public static Result<VerificationCode> IssueForEmail(
        Guid userId,
        EmailAddress email,
        string codeHash,
        VerificationPurpose purpose,
        DateTime createdAtUtc,
        DateTime expiresAtUtc,
        int maxAttempts = 5)
        {
            if (purpose == VerificationPurpose.PhoneConfirmation)
                return Result.Failure<VerificationCode>(VerificationErrors.PurposeMismatch);

            return CreateInternal(
                userId,
                VerificationTargetType.Email,
                email.Value,
                codeHash,
                purpose,
                createdAtUtc,
                expiresAtUtc,
                maxAttempts);
        }

        public static Result<VerificationCode> IssueForPhone(
            Guid userId,
            PhoneNumber phoneNumber,
            string codeHash,
            VerificationPurpose purpose,
            DateTime createdAtUtc,
            DateTime expiresAtUtc,
            int maxAttempts = 5)
        {
            if (purpose == VerificationPurpose.EmailConfirmation)
                return Result.Failure<VerificationCode>(VerificationErrors.PurposeMismatch);

            return CreateInternal(
                userId,
                VerificationTargetType.PhoneNumber,
                phoneNumber.Value,
                codeHash,
                purpose,
                createdAtUtc,
                expiresAtUtc,
                maxAttempts);
        }

        private static Result<VerificationCode> CreateInternal(Guid userId,
            VerificationTargetType targetType,
            string target,
            string codeHash,
            VerificationPurpose purpose,
            DateTime createdAtUtc,
            DateTime expiresAtUtc,
            int maxAttempts = 5)
        {
            if (userId == Guid.Empty)
                return Result.Failure<VerificationCode>(VerificationErrors.InvalidUser);

            if (!Enum.IsDefined(targetType))
                return Result.Failure<VerificationCode>(VerificationErrors.InvalidTargetType);

            if (string.IsNullOrWhiteSpace(target))
                return Result.Failure<VerificationCode>(VerificationErrors.InvalidTarget);

            if (Enum.IsDefined(purpose))
                return Result.Failure<VerificationCode>(VerificationErrors.InvlaidPurpose);

            if (expiresAtUtc <= createdAtUtc)
                return Result.Failure<VerificationCode>(VerificationErrors.InvalidExpiration);

            if (maxAttempts <= 0)
                return Result.Failure<VerificationCode>(VerificationErrors.InvalidMaxAttempts);
            
            var code = new VerificationCode(
                new Guid(),
                userId,
                targetType,
                target,
                codeHash,
                purpose,
                maxAttempts,
                createdAtUtc,
                expiresAtUtc);

            return Result.Success(code);
        }

        public Result Verify(string providedCodeHash,DateTime nowUtc)
        {
            if (Status == VerificationStatus.Verified)
                return Result.Failure(VerificationErrors.AlreadyVerified);

            if (Status == VerificationStatus.Revoked)
                return Result.Failure(VerificationErrors.Revoked);

            if (Status == VerificationStatus.Locked || AttemptCount >= MaxAttempts)
            {
                Status = VerificationStatus.Locked;
                return Result.Failure(VerificationErrors.MaxAttemptsReached);
            }

            if (nowUtc >= ExpiresAtUtc)
            {
                Status = VerificationStatus.Expired;
                return Result.Failure(VerificationErrors.Expired);
            }

            AttemptCount++;
            if(!string.Equals(providedCodeHash,CodeHash, StringComparison.Ordinal))
            {
                if (AttemptCount >= MaxAttempts)
                    Status = VerificationStatus.Locked;
                return Result.Failure<VerificationCode>(VerificationErrors.CodeMismatch);
            }
            Status= VerificationStatus.Verified;
            VerifiedAtUtc = nowUtc;
            return Result.Success();
        }
        public void Revoke()
        {
            if (Status == VerificationStatus.Pending)
                Status = VerificationStatus.Revoked;
        }
    }
}
