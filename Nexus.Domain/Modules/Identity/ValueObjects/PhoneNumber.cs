using Nexus.Domain.Common.Results;
using Nexus.Domain.Common.ValueObjects;
using Nexus.Domain.Modules.Identity.Users.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexus.Domain.Modules.Identity.ValueObjects
{
    public sealed class PhoneNumber : ValueObject
    {
        public CountryCode CountryCode { get; }
        public string NationalNumber { get; }
        public string DialCode => CountryDialCodes.GetDialCode(CountryCode);
        public string Value => $"{DialCode}{NationalNumber}";
        private PhoneNumber() => NationalNumber = string.Empty;
        private PhoneNumber(CountryCode countryCode, string nationalNumber)
        {
            CountryCode= countryCode;
            NationalNumber = nationalNumber;
        }

        public static Result<PhoneNumber> Create(CountryCode countryCode, string nationalNumber)
        {
            if (!Enum.IsDefined(countryCode))
                return Result.Failure<PhoneNumber>(
                    new Error("PhoneNumber.InvalidCountryCode", "Unsupported country code."));

            if (string.IsNullOrWhiteSpace(nationalNumber))
                return Result.Failure<PhoneNumber>(
                    new Error("PhoneNumber.Empty", "Phone number is required."));

            var normalized = NormalizeNationalNumber(countryCode, nationalNumber);
            if (normalized is null)
                return Result.Failure<PhoneNumber>(
                    new Error("PhoneNumber.Invalid", "Phone number format is invalid for the selected country."));

            return Result.Success(new PhoneNumber(countryCode, normalized));
        }

        public static string? NormalizeNationalNumber(CountryCode countryCode, string input)
        {
            var sb=new StringBuilder(input.Trim());
            foreach(char ch in input.Trim())
            {
                if (char.IsAsciiDigit(ch))
                    sb.Append(ch);
                else if (ch is ' ' or '-' or '(' or ')' or '.')
                    continue;
                else
                    return null;
            }
            var digits=sb.ToString();
            if (countryCode is CountryCode.EG or CountryCode.SA or CountryCode.AE or CountryCode.DE && digits.StartsWith('0'))
                digits = digits.TrimStart('0');
            return countryCode switch
            {
                CountryCode.EG => digits.Length == 10 && digits.StartsWith('1') ? digits : null,
                CountryCode.SA => digits.Length == 9 && digits.StartsWith('5') ? digits : null,
                CountryCode.AE => digits.Length == 9 ? digits : null,
                CountryCode.DE => digits.Length is >= 6 and <= 13 ? digits : null,
                CountryCode.US => digits.Length == 10 ? digits : null,
                _ => null
            };
        }
        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return CountryCode;
            yield return NationalNumber;
        }
        public override string ToString() => Value;
    }
}
