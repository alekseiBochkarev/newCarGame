using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Cars
{
    [CreateAssetMenu(menuName = "Parts/BrakePadDatabase")]
    public class BrakePadDatabase : ScriptableObject
    {
        public List<BrakePadData> allBrakePads;

        public List<BrakePadData> GetCompatible(VehicleData vehicle)
        {
            return allBrakePads
                .Where(p => p.compatibleVehicles.Contains(vehicle))
                .ToList();
        }
    }
}