using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

using ProiectParcari.Domain.Parking;
using ProiectParcari.Infrastructure.Persistence;

namespace ProiectParcari.Application.Services
{
    public sealed class ParkingService
    {
        private readonly List<ParkingLot> _parkingLots;
        private readonly JsonFileStorage _storage;
        private readonly string _filePath;
        private readonly ILogger<ParkingService> _logger;

        public ParkingService(List<ParkingLot> parkingLots, JsonFileStorage storage, string filePath, ILogger<ParkingService> logger)
        {
            _parkingLots = parkingLots;
            _storage = storage;
            _filePath = filePath;
            _logger = logger;
        }
        
        public IReadOnlyList<ParkingLot> GetAll()
        {
            return _parkingLots.AsReadOnly();
        }

        public void AddParking(ParkingLot parking)
        {
            _parkingLots.Add(parking);
            _storage.Save(_filePath, _parkingLots);
            _logger.LogInformation("Parcare adaugata: {ParkingName}", parking.Name);
        }

        public void RemoveParking(ParkingLot parking)
        {
            _parkingLots.Remove(parking);
            _storage.Save(_filePath, _parkingLots);
            _logger.LogInformation("Parcare stearsa: {ParkingName}", parking.Name);
        }

        public void UpdateParking(ParkingLot oldParking, ParkingLot newParking)
        {
            int index = _parkingLots.IndexOf(oldParking);
            if(index >= 0)
            {
                _parkingLots[index] = newParking;
                _storage.Save(_filePath, _parkingLots);
                _logger.LogInformation("Parcare modificata: {ParkingName}", newParking.Name);
            }
        }

        public void UpdateZone(ParkingLot parking, Zone oldZone, Zone newZone)
        {
            var pIndex = _parkingLots.IndexOf(parking);
            if (pIndex < 0)
            {
                _logger.LogWarning("Parcare negasita pentru actualizare zona");
                return;
            }

            var updatedParking = parking.WithUpdatedZone(oldZone, newZone);
            _parkingLots[pIndex] = updatedParking;
            _storage.Save(_filePath, _parkingLots);
            _logger.LogInformation("Zona actualizata in parcarea: {ParkingName}", parking.Name);
        }

        public void RemoveZone(ParkingLot parking, Zone zone)
        {
            var index = _parkingLots.IndexOf(parking);
            if (index < 0)
            {
                _logger.LogWarning("Parcare negasita pentru stergere zona");
                return;
            }

            try
            {
                var updatedParking = parking.WithoutZone(zone);
                _parkingLots[index] = updatedParking;
                _storage.Save(_filePath, _parkingLots);
                _logger.LogInformation("Zona stearsa din parcarea: {ParkingName}", parking.Name);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Eroare la stergerea zonei din parcarea: {ParkingName}", parking.Name);
                throw;
            }
        }
    }
}