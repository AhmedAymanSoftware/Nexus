using System;
using System.Collections.Generic;
using System.Text;

namespace Nexus.Domain.Constants
{
    public sealed class AppRoles
    {
        private AppRoles() { }
        public const string Admin = "Admin";
        public const string Customer = "Customer";
        public const string Seller = "Seller";
        public static IReadOnlyList<string> All { get; } = [Admin,Customer,Seller];
    }
}
