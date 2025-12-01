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

        public static void SaveVehicleState(VehicleData data, float kilometers, float fuel, float maxFuel, float damage, float motorRes, float padsRes, float brakeForce, float acceleration, float xp, FuelType fuelType)
        {
            VehicleState state = new VehicleState
            {
                id = data.id,
                kilometers = kilometers,
                fuel = fuel,
                maxFuel = maxFuel,
                damage = damage,
                motorResCurrent = motorRes,
                padsResCurrent = padsRes,
                brakeForce = brakeForce,
                acceleration = acceleration,
                xp = xp,
                fuelType = fuelType,
            };

            string json = JsonUtility.ToJson(state, true);
            File.WriteAllText(GetPath(data.id), json);
        }
        
        public static void SaveVehicleStateSto(VehicleData data,  
            float maxFuel, 
            float fuel, 
            float damage,
            float acceleration,
            float maxAcceleration,
            float brakeForce, 
            float motorResMax, 
            float motorResCurrent,
            float padsResMax,
            float padsResCurrent,
            float brakeForceMax,
            float maxDamage,
            float carryingCapacity,
            float maxSpeed)
        {
            VehicleState state = new VehicleState
            {
                id = data.id,
                maxFuel = maxFuel,
                fuel = fuel,
                damage = damage,
                acceleration = acceleration,
                maxAcceleration = maxAcceleration,
                brakeForce = brakeForce,
                motorResMax = motorResMax,
                motorResCurr = motorResCurrent,
                kolodkiResMax = padsResMax,
                kolodkiResCurr = padsResCurrent,
                maxbrakeForce = brakeForceMax,
                maxdamage = maxDamage,
                carrying = carryingCapacity,
                maxSpeed = maxSpeed
            };

            string json = JsonUtility.ToJson(state, true);
            File.WriteAllText(GetPath(data.id), json);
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