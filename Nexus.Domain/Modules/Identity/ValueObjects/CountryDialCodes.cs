using Nexus.Domain.Modules.Identity.Users.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexus.Domain.Modules.Identity.ValueObjects
{
    public static class CountryDialCodes
    {
        public static string GetDialCode(CountryCode countryCode) => countryCode switch
        {
            CountryCode.EG => "+20",
            CountryCode.SA => "+966",
            CountryCode.AE => "+971",
            CountryCode.DE => "+49",
            CountryCode.US => "+1",
            _ => throw new ArgumentOutOfRangeException(nameof(countryCode), countryCode, "Unsupported country code.")
        };
    }
}
