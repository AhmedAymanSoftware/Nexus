using System;
using System.Collections.Generic;
using System.Text;

namespace Nexus.Domain.Common.ValueObjects
{
    public abstract class ValueObject :IEquatable<ValueObject>
    {
        protected abstract IEnumerable<object?> GetEqualityComponents();

        public bool Equals(ValueObject? other)
        {
            if (other == null) return false;
            if (other.GetType() != this.GetType()) return false;
            return GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
        }

        public override bool Equals(object obj) => Equals(obj as ValueObject);

        public override int GetHashCode()
        {
            return GetEqualityComponents().Aggregate(default(HashCode), (hash, component) =>
            {
                hash.Add(component);
                return hash;
            }).ToHashCode();
        }

        public static bool operator ==(ValueObject? left, ValueObject? right) => Equals(left, right);
        public static bool operator !=(ValueObject? left, ValueObject? right) => !Equals(left, right);
    }
}
