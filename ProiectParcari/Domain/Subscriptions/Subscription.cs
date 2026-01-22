using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ProiectParcari.Domain.Users;
using ProiectParcari.Domain.Parking;


namespace ProiectParcari.Domain.Subscriptions
{
    public sealed class Subscription
    {
        public Guid Id { get; init; }
        public User Client { get; init; } = null!;
        public SubscriptionType Type { get; init; } = null!;
        public Zone Zone { get; init; } = null!;
        public DateTime StartDate { get; init; }
        public DateTime EndDate { get; init; }
        public SubscriptionStatus Status { get; init; }

        public Subscription() { }

        public Subscription
            (
            Guid id,
            User client,
            SubscriptionType type,
            Zone zone,
            DateTime startDate,
            DateTime endDate,
            SubscriptionStatus status
            )
        {
            Id = id;
            Client = client;
            Type = type;
            Zone = zone;
            StartDate = startDate;
            EndDate = endDate;
            Status = status;
        }

        public static Subscription Create
            (
            Guid id,
            User client,
            SubscriptionType type,
            Zone zone,
            DateTime startDate
            )
        {
            return new Subscription
                (
                id,
                client,
                type,
                zone,
                startDate,
                startDate.AddDays(type.DurationInDays),
                SubscriptionStatus.Active
                );
        }

        public Subscription Cancel()
        {
            return new Subscription
                (
                Id,
                Client,
                Type,
                Zone,
                StartDate,
                EndDate,
                SubscriptionStatus.Cancelled
                );
        }

        public static Subscription CreateExpired
            (
            Guid id,
            User client,
            SubscriptionType type,
            Zone zone,
            DateTime startDate,
            DateTime endDate
            )
        {
            return new Subscription
                (
                id,
                client,
                type,
                zone,
                startDate,
                endDate,
                SubscriptionStatus.Expired
                );
        }
    }
}
