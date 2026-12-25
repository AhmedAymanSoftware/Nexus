using Nexus.Domain.Common.Results;
using Nexus.Domain.Common.ValueObjects;
using Nexus.Domain.Modules.Identity.Users.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexus.Domain.Modules.Identity.ValueObjects
{
    public sealed class Address :ValueObject
    {
        public CountryCode CountryCode { get; }
        public string City { get; }
        public string StreetLine1 { get; }
        public string? StreetLine2 { get; }
        public string? StateOrGovernorate { get; }
        public string? PostalCode { get; }
        private Address()
        {
            City = string.Empty;
            StreetLine1 = string.Empty;
        }
        private Address(CountryCode countryCode,string city,string streetLine1,string? streetLine2,string? stateOrGovernorate,string? postalCode)
        {
            CountryCode = countryCode;
            City = city;
            StreetLine1 = streetLine1;
            StreetLine2 = streetLine2;
            StateOrGovernorate = stateOrGovernorate;
            PostalCode = postalCode;
        }
    }
}
