using Nexus.Domain.Common.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;
using Nexus.Domain.Common.Events;

namespace Nexus.Domain.Common.Entities
{
    public abstract class AggregateRoot<TId> : Entity<TId> where TId : notnull
    {
        private readonly List<DomainEvent> _domainEvents = [];
        public IReadOnlyCollection<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        protected AggregateRoot() { }

        protected AggregateRoot(TId id) : base(id) { }
        protected void RaiseDomainEvent(DomainEvent domainEvent)
        {
            _domainEvents.Add(domainEvent);
        }

        protected void ClearDomainEvent()
        {
            _domainEvents.Clear();
        }
    }
}
