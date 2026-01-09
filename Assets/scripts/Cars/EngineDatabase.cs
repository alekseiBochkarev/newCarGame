using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Cars
{
    [CreateAssetMenu(menuName = "Parts/EngineDatabase")]
    public class EngineDatabase : ScriptableObject
    {
        public List<EngineData> allEngines;

        public List<EngineData> GetCompatible(VehicleData vehicle)
        {
            return allEngines
                .Where(e => e.compatibleVehicles.Contains(vehicle))
                .ToList();
        }
    }
}