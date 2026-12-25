using Nexus.Domain.Common.Results;
using Nexus.Domain.Common.ValueObjects;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;

namespace Nexus.Domain.Modules.Identity.ValueObjects
{
    public sealed class EmailAddress :ValueObject
    {
        public string Value { get; }
        private EmailAddress() => Value = string.Empty;
        private EmailAddress(string value) => Value = value;
        
        public static Result<EmailAddress> Create(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return Result.Failure<EmailAddress>(new Error("EmailAddress.Empty", "Email Address is required."));
            }
            var normalized=email.Trim().ToLowerInvariant();
            if(normalized.Length>254 || !MailAddress.TryCreate(normalized,out _))
            {
                return Result.Failure<EmailAddress>(new Error("EmailAddress.Invalid","EmailAddress format is invalid;"));
            }
            return Result.Success(new EmailAddress(normalized));
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
        public override string ToString() => Value;
    }
}
