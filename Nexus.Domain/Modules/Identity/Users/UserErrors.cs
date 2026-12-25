using System;
using System.Collections.Generic;
using System.Text;
using Nexus.Domain.Common.Results;

namespace Nexus.Domain.Modules.Identity.Users
{
    public static class UserErrors
    {
        public static readonly Error AlreadyActive =
            new("User.AlreadyActive", "User is already active.");

        public static readonly Error AlreadySuspended =
            new("User.AlreadySuspended", "User is already suspended.");

        public static readonly Error InvalidName =
            new("User.InvalidName", "First and last names are required.");

        public static readonly Error CannotActivateDeleted =
            new("User.CannotActivateDeleted", "Deleted users cannot be activated.");
        public static readonly Error CannotSuspendDeleted =
            new("User.CannotSuspendDeleted", "Deleted users cannot be suspended.");
    }
}
