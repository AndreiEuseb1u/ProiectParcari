using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

using ProiectParcari.Domain.Subscriptions;
using ProiectParcari.Domain.Users;
using ProiectParcari.Domain.Parking;
using ProiectParcari.Infrastructure.Persistence;


namespace ProiectParcari.Application.Services
{
    public sealed class SubscriptionService
    {
        private readonly List<Subscription> _subscriptions;
        private readonly List<SubscriptionType> _subscriptionTypes;
        private readonly JsonFileStorage? _storage;
        private readonly string? _subscriptionsFilePath;
        private readonly string? _typesFilePath;
        private readonly ILogger<SubscriptionService> _logger;

        public SubscriptionService(
            List<Subscription> subscriptions, 
            List<SubscriptionType> subscriptionTypes,
            JsonFileStorage storage, 
            string subscriptionsFilePath,
            string typesFilePath,
            ILogger<SubscriptionService> logger)
        {
            _subscriptions = subscriptions;
            _subscriptionTypes = subscriptionTypes;
            _storage = storage;
            _subscriptionsFilePath = subscriptionsFilePath;
            _typesFilePath = typesFilePath;
            _logger = logger;
        }

        public IReadOnlyList<SubscriptionType> GetAllSubscriptionTypes()
        {
            return _subscriptionTypes.AsReadOnly();
        }

        public Subscription CreateSubscription
            (
            User client,
            SubscriptionType type,
            Zone zone,
            DateTime startDate
            )
        {
            var activeSubscriptionsOfType = _subscriptions
                .Count(s => s.Client.Id == client.Id && 
                           s.Type.Id == type.Id && 
                           s.Status == SubscriptionStatus.Active);

            if (activeSubscriptionsOfType >= type.MaxSubscriptionsPerClient)
            {
                throw new InvalidOperationException(
                    $"Nu se poate crea abonamentul. Clientul {client.Username} are deja numărul maxim " +
                    $"({type.MaxSubscriptionsPerClient}) de abonamente active de tipul '{type.Name}'.");
            }

            var subscription = Subscription.Create
                (
                Guid.NewGuid(),
                client,
                type,
                zone,
                startDate);

            _subscriptions.Add(subscription);
            _storage?.Save(_subscriptionsFilePath!, _subscriptions);
            _logger.LogInformation("Abonament creat pentru clientul: {Username}, Tip: {Type}, Zona: {Zone}", 
                client.Username, type.Name, zone.Name);

            return subscription;
        }

        public void CancelSubscription(Subscription subscription)
        {
            var cancelled = subscription.Cancel();
            _subscriptions.Remove(subscription);
            _subscriptions.Add(cancelled);
            _storage?.Save(_subscriptionsFilePath!, _subscriptions);
            _logger.LogInformation("Abonament anulat pentru clientul: {Username}", subscription.Client.Username);
        }

        public IReadOnlyList<Subscription> GetByClient(User client)
        {
            return _subscriptions
            .Where(s => s.Client.Id == client.Id)
            .ToList()
            .AsReadOnly();
        }

        // Metode pentru gestionarea tipurilor de abonamente
        public void AddSubscriptionType(SubscriptionType type)
        {
            _subscriptionTypes.Add(type);
            _storage?.Save(_typesFilePath!, _subscriptionTypes);
            _logger.LogInformation("Tip abonament adaugat: {TypeName}", type.Name);
        }

        public void UpdateSubscriptionType(SubscriptionType oldType, SubscriptionType newType)
        {
            var index = _subscriptionTypes.IndexOf(oldType);
            if (index >= 0)
            {
                _subscriptionTypes[index] = newType;
                _storage?.Save(_typesFilePath!, _subscriptionTypes);
                _logger.LogInformation("Tip abonament modificat: {TypeName}", newType.Name);
            }
        }

        public void RemoveSubscriptionType(SubscriptionType type)
        {
            _subscriptionTypes.Remove(type);
            _storage?.Save(_typesFilePath!, _subscriptionTypes);
            _logger.LogInformation("Tip abonament sters: {TypeName}", type.Name);
        }

        // Metode pentru vizualizare abonamente (admin)
        public IReadOnlyList<Subscription> GetAllSubscriptions()
        {
            return _subscriptions.AsReadOnly();
        }

        public IReadOnlyList<Subscription> GetActiveSubscriptions()
        {
            return _subscriptions
                .Where(s => s.Status == SubscriptionStatus.Active)
                .ToList()
                .AsReadOnly();
        }

        public IReadOnlyList<Subscription> GetExpiredSubscriptions()
        {
            return _subscriptions
                .Where(s => s.Status == SubscriptionStatus.Expired)
                .ToList()
                .AsReadOnly();
        }

        // Ajustare stare abonament (admin)
        public void AdjustSubscriptionStatus(Subscription subscription, SubscriptionStatus newStatus)
        {
            var index = _subscriptions.IndexOf(subscription);
            if (index >= 0)
            {
                Subscription updated = newStatus switch
                {
                    SubscriptionStatus.Active => Subscription.Create(subscription.Id, subscription.Client, 
                        subscription.Type, subscription.Zone, subscription.StartDate),
                    SubscriptionStatus.Cancelled => subscription.Cancel(),
                    SubscriptionStatus.Expired => Subscription.CreateExpired(subscription.Id, subscription.Client, 
                        subscription.Type, subscription.Zone, subscription.StartDate, subscription.EndDate),
                    _ => subscription
                };
                
                _subscriptions[index] = updated;
                _storage?.Save(_subscriptionsFilePath!, _subscriptions);
                _logger.LogInformation("Stare abonament ajustata pentru clientul: {Username}", subscription.Client.Username);
            }
        }

        // Reinnoire abonament (client)
        public Subscription RenewSubscription(Subscription oldSubscription)
        {
            var newSubscription = Subscription.Create(
                Guid.NewGuid(),
                oldSubscription.Client,
                oldSubscription.Type,
                oldSubscription.Zone,
                DateTime.Now
            );
            
            _subscriptions.Add(newSubscription);
            _storage?.Save(_subscriptionsFilePath!, _subscriptions);
            _logger.LogInformation("Abonament reinoit pentru clientul: {Username}", oldSubscription.Client.Username);
            
            return newSubscription;
        }
    }
}