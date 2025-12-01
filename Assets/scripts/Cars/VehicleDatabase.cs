using UnityEngine;
using System.Collections.Generic;

namespace Cars
{
    [CreateAssetMenu(fileName = "VehicleDatabase", menuName = "Vehicles/Vehicle Database")]
    public class VehicleDatabase : ScriptableObject
    {
        public List<VehicleEntry> vehicles;
    }

    [System.Serializable]
    public class VehicleEntry
    {
        public int carNumber;
        public VehicleData data;
    }
}