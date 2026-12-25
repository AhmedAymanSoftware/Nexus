using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Nexus.Domain.Common.Enums;
using Nexus.Domain.Common.Results;
namespace Nexus.Domain.Common.ValueObjects
{
    public sealed class Money : ValueObject
    {
        public decimal Amount { get; set; }
        public Currency Currency { get; set; }

        private Money() { }
        private Money(decimal amount, Currency currency)
        {
            Amount= decimal.Round(amount,2,MidpointRounding.AwayFromZero);
            Currency = currency;
        }
        public static Result<Money> Create(decimal amount, Currency currency)
        {
            if (!Enum.IsDefined(currency))
            {
                return Result.Failure<Money>(new Error("Money.InvalidCurrency","Unsupported Currency value."));
            }

            if(amount < 0)
            {
                return Result.Failure<Money>(new Error("Money.NegativeAmount", "Amount cannot be Negative"));
            }
            return Result.Success(new Money(amount, currency));
        }

        public static Money Zero(Currency currency = Currency.EGP) => new(0m, currency);

        public Result<Money> Add(Money other)
        {
            var currencyCheck = EnsureSameCurrency(other);
            if (currencyCheck.IsFailure)
            {
                return Result.Failure<Money>(currencyCheck.Error);
            }
            return Create(Amount+other.Amount, Currency);
        }

        public Result<Money> Subtract(Money other)
        {
            var currencyCheck= EnsureSameCurrency(other);
            if(currencyCheck.IsFailure)
            {
                return Result.Failure<Money>(currencyCheck.Error);
            }

            if (Amount < other.Amount)
            {
                return Result.Failure<Money>(new Error("Money.InsufficientFunds", "Resulting amount cannot be Negative."));
            }
            return Create(Amount-other.Amount, Currency);
        }

        public Result<Money> Multiply(int quantity)
        {
            if(quantity < 0)
            {
                return Result.Failure<Money>(new Error("Money.NegativeQuantity", "Quantity cannot be negative."));
            }
            return Create(Amount *quantity, Currency);
        }

        // general multiplier for rates/factors
        public Result<Money> MultplyBy(decimal factor)
        {
            if (factor < 0)
            {
                return Result.Failure<Money>(new Error("Money.NegativeFactor", "Multiplier cannot be negative."));
            }
            return Create(Amount * factor, Currency);
        }

        public Result<Money> Percentage(decimal percent) => MultplyBy(percent / 100);

        public string CurrencyCode=>Currency.ToString();

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Amount;
            yield return Currency;
        }
        public override string ToString() => $"{Amount.ToString("0.00",CultureInfo.InvariantCulture)} {Currency}";
        private Result EnsureSameCurrency(Money other)
        {
            if(Currency!=other.Currency)
            {
                return Result.Failure(new Error("Money.CurrencyMismatch", $"Cannot operate on different Currencies: {Currency} and {other.Currency}"));
            }
            return Result.Success();
        }
    }

}
