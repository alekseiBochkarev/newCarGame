using System.Linq;
using UnityEngine;

namespace Cars
{
    public static class PartResolver
    {
        public static PartData FindPartById(string partId)
        {
            var holder = VehicleDatabaseHolder.Instance;
            if (holder == null)
            {
                Debug.LogError("VehicleDatabaseHolder.Instance is null");
                return null;
            }

            PartData part;

            part = holder.suspensionDatabase.allSuspensions.FirstOrDefault(p => p.name == partId);
            if (part != null) return part;

            part = holder.brakePadDatabase.allBrakePads.FirstOrDefault(p => p.name == partId);
            if (part != null) return part;

            part = holder.engineDatabase.allEngines.FirstOrDefault(p => p.name == partId);
            if (part != null) return part;

            part = holder.fuelTankDatabase.allFuelTanks.FirstOrDefault(p => p.name == partId);
            if (part != null) return part;

            return null;
        }
    }
}