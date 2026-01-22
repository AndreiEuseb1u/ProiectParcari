using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProiectParcari.Domain.Parking
{
    public sealed class ParkingRules
    {
        public int MaxSubscriptionsPerZone { get; }
        public ParkingRules(int maxSubscriptionsPerZone)
        {
            if (maxSubscriptionsPerZone <= 0)
                throw new ArgumentException("Limita trebuie sa fie pozitiva.");

            MaxSubscriptionsPerZone = maxSubscriptionsPerZone;
        }
    }
}
