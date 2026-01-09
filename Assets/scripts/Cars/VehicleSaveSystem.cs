using System.IO;
using UnityEngine;

namespace Cars
{
    public static class VehicleSaveSystem
    {
        private static string GetPath(string vehicleId)
        {
            return Path.Combine(Application.persistentDataPath, vehicleId + ".json");
        }

        public static void SaveVehicleState(VehicleState state)
        {
            string json = JsonUtility.ToJson(state, true);
            File.WriteAllText(GetPath(state.id), json);
        }

        public static VehicleState LoadVehicleState(string vehicleId)
        {
            string path = GetPath(vehicleId);
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                return JsonUtility.FromJson<VehicleState>(json);
            }

            return null;
        }
    }
}