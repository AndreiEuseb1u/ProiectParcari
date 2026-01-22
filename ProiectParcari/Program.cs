using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using ProiectParcari.Application.Services;
using ProiectParcari.UI;
using ProiectParcari.Infrastructure.Persistence;
using ProiectParcari.Domain.Users;
using ProiectParcari.Domain.Parking;
using ProiectParcari.Domain.Subscriptions;

string dataFolder = Path.Combine(AppContext.BaseDirectory, "Data");

var usersPath = Path.Combine(dataFolder, "users.json");
var parkingsPath = Path.Combine(dataFolder, "parkings.json");
var subscriptionsPath = Path.Combine(dataFolder,"subscriptions.json");
var subscriptionTypesPath = Path.Combine(dataFolder, "subscriptionTypes.json");

var tempStorage = new JsonFileStorage(new Microsoft.Extensions.Logging.Abstractions.NullLogger<JsonFileStorage>());
var users = tempStorage.Load<User>(usersPath);



List<ParkingLot> parkings;
try
{
    parkings = tempStorage.Load<ParkingLot>(parkingsPath);
}
catch (Exception ex)
{
    Console.WriteLine("Exception during Load<ParkingLot>: " + ex);
    try
    {
        Console.WriteLine(File.ReadAllText(parkingsPath));
    }
    catch
    {
        Console.WriteLine("Eroare la citirea parkings.json fajla pentru debug.");
    }
    throw;
}

var subscriptions = tempStorage.Load<Subscription>(subscriptionsPath);
var subscriptionTypes = tempStorage.Load<SubscriptionType>(subscriptionTypesPath);

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        services.AddSingleton<JsonFileStorage>();
        services.AddSingleton<AuthService>(provider => 
            new AuthService(users, provider.GetRequiredService<ILogger<AuthService>>()));
        services.AddSingleton<ParkingService>(provider => 
            new ParkingService(parkings, provider.GetRequiredService<JsonFileStorage>(), parkingsPath, 
                provider.GetRequiredService<ILogger<ParkingService>>()));
        services.AddSingleton<SubscriptionService>(provider => 
            new SubscriptionService(subscriptions, subscriptionTypes, provider.GetRequiredService<JsonFileStorage>(), 
                subscriptionsPath, subscriptionTypesPath, provider.GetRequiredService<ILogger<SubscriptionService>>()));
        services.AddSingleton<ConsoleMenu>();
    })
    .Build();

var menu = host.Services.GetRequiredService<ConsoleMenu>();
menu.Run();

tempStorage.Save(usersPath, users);
tempStorage.Save(subscriptionsPath, subscriptions);
tempStorage.Save(subscriptionTypesPath, subscriptionTypes);

Console.ReadKey();