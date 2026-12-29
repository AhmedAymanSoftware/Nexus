using Nexus.Domain.Common.Abstractions;
using Nexus.Domain.Common.Entities;
using Nexus.Domain.Common.Results;
using Nexus.Domain.Modules.Identity.Users.Events;
using Nexus.Domain.Modules.Identity.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexus.Domain.Modules.Identity.Users
{
    public sealed class User : AggregateRoot<Guid>, ISoftDeletable
    {
        public EmailAddress Email { get; private set; } = default!;
        public PhoneNumber? PhoneNumber { get; private set; }
        public Address? Address { get; private set; }
        public string FirstName { get; private set; } = string.Empty;
        public string LastName { get; private set; } = string.Empty;
        public UserStatus Status { get; private set; }
        public bool IsDeleted { get; private set; }
        public DateTimeOffset? DeletedAtUtc { get; private set; }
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
        Address? address = null)
        {
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
                return Result.Failure<User>(
                    UserErrors.InvalidName);
            var user = new User(id
                , email
                , firstName
                , lastName
                , phoneNumber
                , address
                , UserStatus.PendingVerification);
            user.RaiseDomainEvent(new UserRegisteredDomainEvent(user.Id, user.Email.Value, DateTime.UtcNow));
            return Result.Success(user);
        }

        public Result Activate(string reason = "Verified")
        {
            if (IsDeleted == true)
                return Result.Failure(UserErrors.CannotActivateDeleted);
            if (Status == UserStatus.Active)
                return Result.Failure(UserErrors.AlreadyActive);
            var previous = Status;
            Status = UserStatus.Active;
            RaiseDomainEvent(new UserStatusChangedDomainEvent(Id, previous, Status, reason, DateTime.UtcNow));
            return Result.Success();
        }

        public Result Suspend(string reason)
        {
            if (IsDeleted == true)
                return Result.Failure(UserErrors.CannotSuspendDeleted);
            if (Status == UserStatus.Suspended)
                return Result.Failure(UserErrors.AlreadySuspended);
            var previous = Status;
            Status = UserStatus.Suspended;
            RaiseDomainEvent(new UserStatusChangedDomainEvent(Id, previous, Status, reason, DateTime.UtcNow));
            return Result.Success();
        }

        public Result UpdateProfile(
        string firstName,
        string lastName,
        PhoneNumber? phoneNumber,
        Address? address)
        {
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
                return Result.Failure(UserErrors.InvalidName);
            FirstName = firstName.Trim();
            LastName = lastName.Trim();
            PhoneNumber = phoneNumber;
            Address = address;
            return Result.Success();
        }

        public void SoftDelete(DateTime deletedAtUtc)
        {
            if (IsDeleted) return;
            IsDeleted = true;
            DeletedAtUtc = deletedAtUtc;
            Status = UserStatus.Deactivated;
        }
    }
}
