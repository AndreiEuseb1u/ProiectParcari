using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProiectParcari.Domain.Parking
{
    public sealed class Zone
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = "";
        public int Capacity { get; init; }

        public Zone()
        { }

        public Zone(Guid id, string name, int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentException("Capacitatea trebuie sa fie mai mare decat 0.");

            Id = id;
            Name = name;
            Capacity = capacity;
        }
    }
}
