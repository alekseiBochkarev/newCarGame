using UnityEngine;
using UnityEngine.Serialization;

namespace Cars
{
    public enum FuelType
    {
        Gasoline,
        Gas,
        Diesel,
        Methane
    }
    
    
    [CreateAssetMenu(fileName = "NewVehicleData", menuName = "Vehicles/Vehicle Data")]
    public class VehicleData : ScriptableObject
    {
        public GameObject vehiclePrefab;
        
        [FormerlySerializedAs("ID")] public string id;
        [FormerlySerializedAs("DisplayName")] public string displayName;
        [FormerlySerializedAs("Kilometers")] public float kilometers;
        [FormerlySerializedAs("Fuel")] public float fuel;
        [FormerlySerializedAs("MaxFuel")] public float maxFuel;
        [FormerlySerializedAs("Damage")] public float damage;

        [FormerlySerializedAs("CarryingCapacity")]
        public float carryingCapacity;

        [FormerlySerializedAs("MaxSpeed")] public float maxSpeed;
        [FormerlySerializedAs("MaxBackSpeed")] public float maxBackSpeed;
        [FormerlySerializedAs("Acceleration")] public float acceleration;

        [FormerlySerializedAs("Deacceleration")]
        public float deacceleration;

        [FormerlySerializedAs("BrakeForce")] public float brakeForce;
        [FormerlySerializedAs("MotorResMax")] public float motorResMax;

        [FormerlySerializedAs("MotorResCurrent")]
        public float motorResCurrent;

        [FormerlySerializedAs("PadsResMax")] public float padsResMax; //колодки

        [FormerlySerializedAs("PadsResCurrent")]
        public float padsResCurrent;

        [FormerlySerializedAs("MaxAcceleration")]
        public float maxAcceleration;

        [FormerlySerializedAs("MaxBrakeForce")]
        public float maxBrakeForce;

        [FormerlySerializedAs("MaxDamage")] public float maxDamage;
        [FormerlySerializedAs("IsActive")] public bool isActive;
        [FormerlySerializedAs("Price")] public int price;
        
        public FuelType fuelType;
    }
}