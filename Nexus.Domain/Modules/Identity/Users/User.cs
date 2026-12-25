using Nexus.Domain.Common.Abstractions;
using Nexus.Domain.Common.Entities;
using Nexus.Domain.Common.Results;
using Nexus.Domain.Modules.Identity.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexus.Domain.Modules.Identity.Users
{
    public sealed class User : AggregateRoot<Guid>,ISoftDeletable
    {
        public EmailAddress Email { get; private set; } = default!;
        public PhoneNumber? PhoneNumber { get; private set; }
        public Address? Address { get; private set; }
        public string FirstName { get; private set; } = string.Empty;
        public string LastName { get; private set; } = string.Empty;
        public UserStatus Status { get; private set; }
        public bool IsDeleted { get; private set; }
        public DateTime? DeletedAtUtc { get; private set; }
        private User() { }

        private User(
        Guid id,
        EmailAddress email,
        string firstName,
        string lastName,
        PhoneNumber? phoneNumber,
        Address? address,
        UserStatus status) : base(id)
        {
            Email = email;
            FirstName = firstName;
            LastName = lastName;
            PhoneNumber = phoneNumber;
            Address = address;
            Status = status;
        }
        public static Result<User> Register(
        Guid id,
        EmailAddress email,
        string firstName,
        string lastName,
        PhoneNumber? phoneNumber = null,
        Address? address = null);

        public Result Activate(string reason = "Verified");

        public Result Suspend(string reason);

        public Result UpdateProfile(
        string firstName,
        string lastName,
        PhoneNumber? phoneNumber,
        Address? address);

        public void SoftDelete(DateTime deletedAtUtc);
    }
}
