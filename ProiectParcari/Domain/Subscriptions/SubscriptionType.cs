using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProiectParcari.Domain.Subscriptions
{
    public sealed class SubscriptionType
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = "";
        public decimal Price { get; init; }
        public int DurationInDays {  get; init; }
        public int MaxSubscriptionsPerClient {  get; init; }

        public SubscriptionType() { }

        public SubscriptionType
            (Guid id,
            string name,
            decimal price,
            int durationInDays,
            int maxSubscriptionsPerClient
            )
        {
            if (price <= 0)
                throw new ArgumentException("Pretul trebuie sa fie pozitiv");
            if (durationInDays <= 0)
                throw new ArgumentException("Durata trebuie sa fie pozitiva");
            if (maxSubscriptionsPerClient <= 0)
                throw new ArgumentException("Numarul trebuie sa fie pozitiv");

            Id = id;
            Name = name;
            Price = price;
            DurationInDays = durationInDays;
            MaxSubscriptionsPerClient = maxSubscriptionsPerClient;
        }
    }
}
