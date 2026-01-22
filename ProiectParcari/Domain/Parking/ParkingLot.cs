using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace ProiectParcari.Domain.Parking
{
    public sealed class ParkingLot
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = "";
        private List<Zone> _zones = new();
        
        [JsonIgnore]
        public IReadOnlyList<Zone> ZonesReadOnly => _zones.AsReadOnly();
        
        public List<Zone> Zones 
        { 
            get => _zones;
            init => _zones = value ?? new List<Zone>(); 
        }

        public ParkingLot()
        {
            _zones = new List<Zone>();
        }

        public ParkingLot(Guid id, string name, List<Zone> zones)
        {
            if (zones == null || zones.Count == 0)
                throw new ArgumentException("Parcarea trebuie sa contina cel putin o zona.");
            Id = id;
            Name = name;
            _zones = new List<Zone>(zones);
        }

        public ParkingLot WithName(string newName)
        {
            return new ParkingLot(Id, newName, _zones);
        }

        public ParkingLot WithZone(Zone zone)
        {
            var newZones = new List<Zone>(_zones) { zone };
            return new ParkingLot(Id, Name, newZones);
        }

        public ParkingLot WithoutZone(Zone zone)
        {
            var newZones = _zones.Where(z => z.Id != zone.Id).ToList();
            if (newZones.Count == 0)
                throw new InvalidOperationException("Parcarea trebuie sa aiba cel putin o zona.");
            return new ParkingLot(Id, Name, newZones);
        }

        public ParkingLot WithUpdatedZone(Zone oldZone, Zone newZone)
        {
            var newZones = _zones.Select(z => z.Id == oldZone.Id ? newZone : z).ToList();
            return new ParkingLot(Id, Name, newZones);
        }
    }
}