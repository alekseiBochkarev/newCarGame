using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Cars
{
    [CreateAssetMenu(menuName = "Parts/SuspensionDatabase")]
    public class SuspensionDatabase : ScriptableObject
    {
        public List<SuspensionData> allSuspensions;

        public List<SuspensionData> GetCompatible(VehicleData vehicle)
        {
            return allSuspensions
                .Where(s => s.compatibleVehicles.Contains(vehicle))
                .ToList();
        }
    }
}