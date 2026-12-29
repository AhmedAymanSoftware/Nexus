using Nexus.Domain.Common.Results;
using Nexus.Domain.Common.ValueObjects;
using Nexus.Domain.Modules.Identity.Users.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexus.Domain.Modules.Identity.ValueObjects
{
    public sealed class Address : ValueObject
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
        private Address(CountryCode countryCode
            , string city
            , string streetLine1
            , string? streetLine2
            , string? stateOrGovernorate
            , string? postalCode)
        {
            CountryCode = countryCode;
            City = city;
            StreetLine1 = streetLine1;
            StreetLine2 = streetLine2;
            StateOrGovernorate = stateOrGovernorate;
            PostalCode = postalCode;
        }

        public static Result<Address> Create(CountryCode countryCode
            , string city
            , string streetLine1
            , string? streetLine2
            , string? stateOrGovernorate
            , string? postalCode)
        {
            if (!Enum.IsDefined(countryCode))
                return Result.Failure<Address>
                    (new Error("Address.InvalidCountryCode", "Unsupported Country code."));

            if (string.IsNullOrWhiteSpace(city))
                return Result.Failure<Address>(
                    new Error("Address.CityRequired", "City is required."));

            if (string.IsNullOrWhiteSpace(streetLine1))
                return Result.Failure<Address>(
                    new Error("Address.StreetRequired", "Street address is required"));

            return Result.Success(new Address(
                countryCode,
                city.Trim(),
                streetLine1.Trim(),
                string.IsNullOrWhiteSpace(streetLine2) ? null : streetLine2.Trim(),
                string.IsNullOrWhiteSpace(stateOrGovernorate) ? null : stateOrGovernorate.Trim(),
                string.IsNullOrWhiteSpace(postalCode) ? null : postalCode.Trim()));
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return CountryCode;
            yield return City;
            yield return StreetLine1;
            yield return StreetLine2;
            yield return StateOrGovernorate;
            yield return PostalCode;
        }

        public override string ToString()
        {
            var parts = new List<string> { StreetLine1 };
            if (!string.IsNullOrWhiteSpace(StreetLine2)) parts.Add(StreetLine2);
            parts.Add(City);
            if (!string.IsNullOrWhiteSpace(StateOrGovernorate)) parts.Add(StateOrGovernorate);
            if (!string.IsNullOrWhiteSpace(PostalCode)) parts.Add(PostalCode);
            parts.Add(CountryCode.ToString());

            return string.Join(", ", parts);
        }
    }
}
