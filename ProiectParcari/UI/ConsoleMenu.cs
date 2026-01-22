using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ProiectParcari.Application.Services;
using ProiectParcari.Domain.Users;
using ProiectParcari.Domain.Parking;
using ProiectParcari.Domain.Subscriptions;
using ProiectParcari.Infrastructure.Persistence;
using Microsoft.Extensions.Logging.Configuration;

namespace ProiectParcari.UI
{
    public sealed class ConsoleMenu
    {
        private readonly AuthService _authService;
        private readonly ParkingService _parkingService;
        private readonly SubscriptionService _subscriptionService;

        public ConsoleMenu
            (
            AuthService authService,
            ParkingService parkingService,
            SubscriptionService subscriptionService
            )
        {
            _authService = authService;
            _parkingService = parkingService;
            _subscriptionService = subscriptionService;
        }

        public void Run()
        {
            Console.WriteLine("------Sistem pentru abonamente de parcare------");

            User? user = null;
            while (user == null)
            {
                Console.WriteLine("Username: ");
                var username = (Console.ReadLine() ?? "").Trim();

                Console.WriteLine("Parola: ");
                var password = (Console.ReadLine() ?? "").Trim();

                user = _authService.Authenticate(username, password);

                if (user == null)
                    Console.WriteLine("Nume de utilizator sau parola incorecta");
            }

            if (user.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                AdminMenu(user);
            else if (user.Role.Equals("Client", StringComparison.OrdinalIgnoreCase))
                ClientMenu(user);
        }

        private void AdminMenu(User admin)
        {
            while (true)
            {
                Console.WriteLine("\n ------MENIU ADMIN------");
                Console.WriteLine("1. Toate parcarile");
                Console.WriteLine("2. Adaugare parcare");
                Console.WriteLine("3. Modificare parcari");
                Console.WriteLine("4. Gestionare tipuri abonamente");
                Console.WriteLine("5. Vizualizare abonamente");
                Console.WriteLine("6. Ajustare stare abonament");
                Console.WriteLine("0. Iesire din meniu");

                Console.Write("Optiunea: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        var lots = _parkingService.GetAll();
                        if (lots.Count == 0)
                        {
                            Console.WriteLine("Nu exista parcari adaugate");
                        }
                        else
                        {
                            foreach (var lot in lots)
                            {

                                Console.WriteLine($"{lot.Name} ({lot.ZonesReadOnly.Count} zone):");
                                foreach (var zone in lot.ZonesReadOnly)
                                {
                                    Console.WriteLine($"{zone.Name} - Capacitate: {zone.Capacity}");
                                }
                            }
                        }
                        break;
                    case "2":
                        Console.WriteLine("Numele parcarii noi: ");
                        var name = Console.ReadLine() ?? "";

                        var zones = new List<Zone>();
                        bool addingZones = true;

                        while (addingZones)
                        {
                            Console.Write("Numele zonei: ");
                            var zoneName = Console.ReadLine() ?? "";

                            Console.Write("Capacitatea zonei: ");
                            if (!int.TryParse(Console.ReadLine(), out int capacity) || capacity <= 0)
                            {
                                Console.WriteLine("Capacitatea trebuie sa fie pozitiva");
                                continue;
                            }

                            zones.Add(new Zone(Guid.NewGuid(), zoneName, capacity));
                            Console.Write("Adaugati alta zona? (da/nu): ");
                            var ans = Console.ReadLine()?.Trim().ToLower();
                            if (ans != "da")
                                addingZones = false;
                        }



                        _parkingService.AddParking(new ParkingLot(
                            Guid.NewGuid(), name, zones));
                        Console.WriteLine("Parcare adaugata");
                        break;
                    case "3":
                        EditOrDeleteParking();
                        break;
                    case "4":
                        ManageSubscriptionTypes();
                        break;
                    case "5":
                        ViewAllSubscriptions();
                        break;
                    case "6":
                        AdjustSubscriptionStatus();
                        break;
                    case "0":
                        return;
                }
            }
        }

        private void ClientMenu(User client)
        {
            while (true)
            {
                Console.WriteLine("\n ------MENIU CLIENT------");
                Console.WriteLine("1. Abonamentele mele");
                Console.WriteLine("2. Cumpara abonament");
                Console.WriteLine("3. Cauta parcari");
                Console.WriteLine("4. Reinnoire abonament");
                Console.WriteLine("5. Anulare abonament");
                Console.WriteLine("6. Istoric abonamente");
                Console.WriteLine("0. Iesire");

                Console.Write("Optiunea: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        var subs = _subscriptionService.GetByClient(client);
                        foreach (var s in subs)
                            Console.WriteLine($"{s.Type.Name} - {s.Status} ({s.StartDate.ToShortDateString()} -> {s.EndDate.ToShortDateString()})");
                        break;
                    case "2":
                        BuySubscription(client);
                        break;
                    case "3":
                        SearchParkings();
                        break;
                    case "4":
                        RenewSubscription(client);
                        break;
                    case "5":
                        CancelClientSubscription(client);
                        break;
                    case "6":
                        ViewSubscriptionHistory(client);
                        break;
                    case "0":
                        return;
                }
            }
        }

        private void BuySubscription(User client)
        {
            var parkings = _parkingService.GetAll();

            if (parkings.Count == 0)
            {
                Console.WriteLine("Nu exista parcari disponibile");
                return;
            }

            Console.WriteLine("Alegeti parcarea:");
            for (int i = 0; i < parkings.Count; i++)
                Console.WriteLine($"{i + 1}. {parkings[i].Name}");

            if (!int.TryParse(Console.ReadLine(), out int pIndex) ||
                pIndex < 1 || pIndex > parkings.Count)
            {
                Console.WriteLine("Optiune invalida");
                return;
            }

            var parking = parkings[pIndex - 1];

            if (parking.ZonesReadOnly.Count == 0)
            {
                Console.WriteLine("Parcarea nu are zone.");
                return;
            }
            Console.WriteLine("Alegeti zona: ");
            for (int i = 0; i < parking.ZonesReadOnly.Count; i++)
                Console.WriteLine($"{i + 1}. {parking.ZonesReadOnly[i].Name} (Capacitate: {parking.ZonesReadOnly[i].Capacity})");
            if (!int.TryParse(Console.ReadLine(), out int zIndex) ||
                zIndex < 1 || zIndex > parking.ZonesReadOnly.Count)
            {
                Console.WriteLine("Optiune invalida");
                return;
            }

            var zone = parking.ZonesReadOnly[zIndex - 1];

            var types = _subscriptionService.GetAllSubscriptionTypes();
            Console.WriteLine("Alegeti tipul de abonament:");
            for (int i = 0; i < types.Count; i++)
                Console.WriteLine($"{i + 1}. {types[i].Name} - {types[i].Price} Lei");
            if (!int.TryParse(Console.ReadLine(), out int tIndex) || tIndex < 1 || tIndex > types.Count)
            {
                Console.WriteLine("Optiune invalida");
                return;
            }

            var type = types[tIndex - 1];

            var activeInZone = _subscriptionService
                .GetByClient(client)
                .Count(s => s.Zone.Id == zone.Id && s.Status == SubscriptionStatus.Active);

            if (activeInZone >= zone.Capacity)
            {
                Console.WriteLine("Zona este plina");
                return;
            }

            try
            {
                var sub = _subscriptionService.CreateSubscription(client, type, zone, DateTime.Now);
                Console.WriteLine($"Abonament creat, valabil pana la {sub.EndDate:d}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Eroare: {ex.Message}");
            }
        }

        public void EditOrDeleteParking()
        {
            var parkings = _parkingService.GetAll();
            if(parkings.Count ==0)
            {
                Console.WriteLine("Nu exista parcari adaugate");
                return;
            }

            Console.WriteLine("Alegeti parcarea:");
            for(int i=0; i<parkings.Count;i++)
                Console.WriteLine($"{i + 1}. {parkings[i].Name}");
            
            if(!int.TryParse(Console.ReadLine(), out int pIndex)||
                pIndex <1 || pIndex > parkings.Count)
            {
                Console.WriteLine("Optiune invalida");
                return;
            }

            var parking = parkings[pIndex - 1];
            Console.WriteLine($"1. Schimbati numele parcarii \n2. Sterge parcare \n3. Editare zone \n0. Inapoi");
            var action = Console.ReadLine()?.Trim();

            switch(action)
            {
                case "1":
                    Console.Write("Introduceti numele nou: ");
                    var newName = Console.ReadLine() ?? "";
                    _parkingService.UpdateParking
                        (
                        parking,
                        new ParkingLot(parking.Id, newName, parking.ZonesReadOnly.ToList()));
                    Console.WriteLine("Nume modificat");
                    break;
                case "2":
                    _parkingService.RemoveParking(parking);
                    Console.WriteLine("Parcarea stearsa");
                    break;
                case "3":
                    EditZones(parking);
                    break;
                case "0":
                    return;


            }
        }

        private void EditZones(ParkingLot parking)
        {
            if(parking.ZonesReadOnly.Count == 0)
            {
                Console.WriteLine("Nu exista zone in aceasta parcare");
                return;
            }

            Console.WriteLine("Alegeti zona:");
            for (int i = 0; i < parking.ZonesReadOnly.Count; i++)
                Console.WriteLine($"{i + 1}. {parking.ZonesReadOnly[i].Name} - Capacitate: {parking.ZonesReadOnly[i].Capacity}");

            if(!int.TryParse(Console.ReadLine(), out int zIndex) ||
                zIndex <1 || zIndex > parking.ZonesReadOnly.Count)
            {
                Console.WriteLine("Optiune invalida");
                return;
            }

            var zone = parking.ZonesReadOnly[zIndex - 1];

            Console.WriteLine($"1. Schimba numele zonei \n2. Schimba capacitatea \n3. Sterge zona \n0. Inapoi");
            var action = Console.ReadLine()?.Trim();

            switch (action)
            {
                case "1":
                    Console.Write("Introdu numele nou: ");
                    var newName = Console.ReadLine()?.Trim() ?? zone.Name;

                    _parkingService.UpdateZone(parking, zone, new Zone(zone.Id, newName, zone.Capacity));
                    Console.WriteLine("Nume zonei schimbat");
                    break;
                case "2":
                    Console.Write("Introduceti capacitatea noua: ");
                    if(int.TryParse(Console.ReadLine(), out int newCap) && newCap >0)
                    {
                        _parkingService.UpdateZone(parking, zone, new Zone(zone.Id, zone.Name, newCap));
                        Console.WriteLine("Capacitatea zonei schimbata");
                    }
                    else
                    {
                        Console.WriteLine("Valoare invalida");
                    }
                    break;
                case "3":
                    _parkingService.RemoveZone(parking, zone);
                    Console.WriteLine("Zona stearsa");
                    break;
                case "0":
                    return;
            }
        }

        // Gestionare tipuri abonamente (Admin)
        private void ManageSubscriptionTypes()
        {
            while (true)
            {
                Console.WriteLine("\n--- Gestionare Tipuri Abonamente ---");
                Console.WriteLine("1. Vizualizare tipuri");
                Console.WriteLine("2. Adaugare tip nou");
                Console.WriteLine("3. Modificare tip");
                Console.WriteLine("4. Stergere tip");
                Console.WriteLine("0. Inapoi");

                Console.Write("Optiunea: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        var types = _subscriptionService.GetAllSubscriptionTypes();
                        if (types.Count == 0)
                        {
                            Console.WriteLine("Nu exista tipuri de abonamente");
                        }
                        else
                        {
                            foreach (var t in types)
                                Console.WriteLine($"{t.Name} - {t.Price} Lei - {t.DurationInDays} zile - Max {t.MaxSubscriptionsPerClient}");
                        }
                        break;
                    case "2":
                        Console.Write("Nume tip: ");
                        var name = Console.ReadLine() ?? "";
                        Console.Write("Pret: ");
                        if (!decimal.TryParse(Console.ReadLine(), out decimal price))
                        {
                            Console.WriteLine("Pret invalid");
                            break;
                        }
                        Console.Write("Durata (zile): ");
                        if (!int.TryParse(Console.ReadLine(), out int duration))
                        {
                            Console.WriteLine("Durata invalida");
                            break;
                        }
                        Console.Write("Maxim abonamente per client: ");
                        if (!int.TryParse(Console.ReadLine(), out int maxSubs))
                        {
                            Console.WriteLine("Numar invalid");
                            break;
                        }
                        _subscriptionService.AddSubscriptionType(new SubscriptionType(Guid.NewGuid(), name, price, duration, maxSubs));
                        Console.WriteLine("Tip abonament adaugat");
                        break;
                    case "3":
                        EditSubscriptionType();
                        break;
                    case "4":
                        DeleteSubscriptionType();
                        break;
                    case "0":
                        return;
                }
            }
        }

        private void EditSubscriptionType()
        {
            var types = _subscriptionService.GetAllSubscriptionTypes();
            if (types.Count == 0)
            {
                Console.WriteLine("Nu exista tipuri de abonamente");
                return;
            }

            Console.WriteLine("Alegeti tipul:");
            for (int i = 0; i < types.Count; i++)
                Console.WriteLine($"{i + 1}. {types[i].Name}");

            if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > types.Count)
            {
                Console.WriteLine("Optiune invalida");
                return;
            }

            var oldType = types[index - 1];
            Console.Write($"Nume nou ({oldType.Name}): ");
            var name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name)) name = oldType.Name;

            Console.Write($"Pret nou ({oldType.Price}): ");
            var priceStr = Console.ReadLine();
            decimal price = string.IsNullOrWhiteSpace(priceStr) ? oldType.Price : decimal.Parse(priceStr);

            Console.Write($"Durata noua ({oldType.DurationInDays}): ");
            var durationStr = Console.ReadLine();
            int duration = string.IsNullOrWhiteSpace(durationStr) ? oldType.DurationInDays : int.Parse(durationStr);

            Console.Write($"Max abonamente nou ({oldType.MaxSubscriptionsPerClient}): ");
            var maxStr = Console.ReadLine();
            int maxSubs = string.IsNullOrWhiteSpace(maxStr) ? oldType.MaxSubscriptionsPerClient : int.Parse(maxStr);

            var newType = new SubscriptionType(oldType.Id, name, price, duration, maxSubs);
            _subscriptionService.UpdateSubscriptionType(oldType, newType);
            Console.WriteLine("Tip abonament modificat");
        }

        private void DeleteSubscriptionType()
        {
            var types = _subscriptionService.GetAllSubscriptionTypes();
            if (types.Count == 0)
            {
                Console.WriteLine("Nu exista tipuri de abonamente");
                return;
            }

            Console.WriteLine("Alegeti tipul de sters:");
            for (int i = 0; i < types.Count; i++)
                Console.WriteLine($"{i + 1}. {types[i].Name}");

            if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > types.Count)
            {
                Console.WriteLine("Optiune invalida");
                return;
            }

            _subscriptionService.RemoveSubscriptionType(types[index - 1]);
            Console.WriteLine("Tip abonament sters");
        }

        // Vizualizare abonamente (Admin)
        private void ViewAllSubscriptions()
        {
            Console.WriteLine("\n--- Vizualizare Abonamente ---");
            Console.WriteLine("1. Toate abonamentele");
            Console.WriteLine("2. Abonamente active");
            Console.WriteLine("3. Abonamente expirate");
            Console.WriteLine("0. Inapoi");

            Console.Write("Optiunea: ");
            var choice = Console.ReadLine();

            IReadOnlyList<Subscription> subs = choice switch
            {
                "1" => _subscriptionService.GetAllSubscriptions(),
                "2" => _subscriptionService.GetActiveSubscriptions(),
                "3" => _subscriptionService.GetExpiredSubscriptions(),
                _ => new List<Subscription>().AsReadOnly()
            };

            if (subs.Count == 0)
            {
                Console.WriteLine("Nu exista abonamente");
                return;
            }

            foreach (var s in subs)
            {
                Console.WriteLine($"Client: {s.Client.Username} | Tip: {s.Type.Name} | Zona: {s.Zone.Name} | Status: {s.Status} | {s.StartDate:d} -> {s.EndDate:d}");
            }
        }

        // Ajustare stare abonament (Admin)
        private void AdjustSubscriptionStatus()
        {
            var subs = _subscriptionService.GetAllSubscriptions();
            if (subs.Count == 0)
            {
                Console.WriteLine("Nu exista abonamente");
                return;
            }

            Console.WriteLine("Alegeti abonamentul:");
            for (int i = 0; i < subs.Count; i++)
                Console.WriteLine($"{i + 1}. {subs[i].Client.Username} - {subs[i].Type.Name} - {subs[i].Status}");

            if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > subs.Count)
            {
                Console.WriteLine("Optiune invalida");
                return;
            }

            var sub = subs[index - 1];
            Console.WriteLine("Noul status:");
            Console.WriteLine("1. Active");
            Console.WriteLine("2. Cancelled");
            Console.WriteLine("3. Expired");

            Console.Write("Optiunea: ");
            var statusChoice = Console.ReadLine();

            SubscriptionStatus newStatus = statusChoice switch
            {
                "1" => SubscriptionStatus.Active,
                "2" => SubscriptionStatus.Cancelled,
                "3" => SubscriptionStatus.Expired,
                _ => sub.Status
            };

            _subscriptionService.AdjustSubscriptionStatus(sub, newStatus);
            Console.WriteLine("Status abonament ajustat");
        }

        // Cautare parcari (Client)
        private void SearchParkings()
        {
            Console.Write("Cautare parcare (nume): ");
            var searchTerm = Console.ReadLine()?.ToLower() ?? "";

            var parkings = _parkingService.GetAll()
                .Where(p => p.Name.ToLower().Contains(searchTerm))
                .ToList();

            if (parkings.Count == 0)
            {
                Console.WriteLine("Nu s-au gasit parcari");
                return;
            }

            foreach (var p in parkings)
            {
                Console.WriteLine($"\n{p.Name}:");
                foreach (var z in p.ZonesReadOnly)
                    Console.WriteLine($"  {z.Name} - Capacitate: {z.Capacity}");
            }
        }

        // Reinnoire abonament (Client)
        private void RenewSubscription(User client)
        {
            var subs = _subscriptionService.GetByClient(client);
            if (subs.Count == 0)
            {
                Console.WriteLine("Nu aveti abonamente");
                return;
            }

            Console.WriteLine("Alegeti abonamentul de reinoit:");
            for (int i = 0; i < subs.Count; i++)
                Console.WriteLine($"{i + 1}. {subs[i].Type.Name} - {subs[i].Zone.Name} - {subs[i].Status}");

            if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > subs.Count)
            {
                Console.WriteLine("Optiune invalida");
                return;
            }

            var oldSub = subs[index - 1];
            var newSub = _subscriptionService.RenewSubscription(oldSub);
            Console.WriteLine($"Abonament reinoit, valabil pana la {newSub.EndDate:d}");
        }

        // Anulare abonament (Client)
        private void CancelClientSubscription(User client)
        {
            var subs = _subscriptionService.GetByClient(client)
                .Where(s => s.Status == SubscriptionStatus.Active)
                .ToList();

            if (subs.Count == 0)
            {
                Console.WriteLine("Nu aveti abonamente active");
                return;
            }

            Console.WriteLine("Alegeti abonamentul de anulat:");
            for (int i = 0; i < subs.Count; i++)
                Console.WriteLine($"{i + 1}. {subs[i].Type.Name} - {subs[i].Zone.Name}");

            if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > subs.Count)
            {
                Console.WriteLine("Optiune invalida");
                return;
            }

            _subscriptionService.CancelSubscription(subs[index - 1]);
            Console.WriteLine("Abonament anulat");
        }

        // Istoric abonamente (Client)
        private void ViewSubscriptionHistory(User client)
        {
            var subs = _subscriptionService.GetByClient(client);
            if (subs.Count == 0)
            {
                Console.WriteLine("Nu aveti abonamente");
                return;
            }

            Console.WriteLine("\n--- Abonamente Active ---");
            var active = subs.Where(s => s.Status == SubscriptionStatus.Active).ToList();
            if (active.Count == 0)
                Console.WriteLine("Niciun abonament activ");
            else
                foreach (var s in active)
                    Console.WriteLine($"{s.Type.Name} - {s.Zone.Name} ({s.StartDate:d} -> {s.EndDate:d})");

            Console.WriteLine("\n--- Abonamente Expirate ---");
            var expired = subs.Where(s => s.Status == SubscriptionStatus.Expired).ToList();
            if (expired.Count == 0)
                Console.WriteLine("Niciun abonament expirat");
            else
                foreach (var s in expired)
                    Console.WriteLine($"{s.Type.Name} - {s.Zone.Name} ({s.StartDate:d} -> {s.EndDate:d})");

            Console.WriteLine("\n--- Abonamente Anulate ---");
            var cancelled = subs.Where(s => s.Status == SubscriptionStatus.Cancelled).ToList();
            if (cancelled.Count == 0)
                Console.WriteLine("Niciun abonament anulat");
            else
                foreach (var s in cancelled)
                    Console.WriteLine($"{s.Type.Name} - {s.Zone.Name} ({s.StartDate:d} -> {s.EndDate:d})");
        }
    }
}
