using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Cars
{
    [CreateAssetMenu(menuName = "Parts/FuelTankDatabase")]
    public class FuelTankDatabase : ScriptableObject
    {
        public List<FuelTankData> allFuelTanks;

        public List<FuelTankData> GetCompatible(VehicleData vehicle)
        {
            return allFuelTanks
                .Where(t => t.compatibleVehicles.Contains(vehicle))
                .ToList();
        }
    }
}