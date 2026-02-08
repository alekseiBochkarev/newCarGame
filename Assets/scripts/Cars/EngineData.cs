using UnityEngine;

namespace Cars
{
    //Двигатель
    [CreateAssetMenu(menuName = "Parts/Engine")]
    public class EngineData : PartData, IAppliablePart
    {
        public float maxDamage;
        public FuelType fuelType;
        public float maxSpeed;
        public float acceleration;
        public float motorResMax;
        public override float MaxDurability => motorResMax;

        public override bool HasDurability => true;

        public void ApplyTo(VehicleState vehicle)
        {
            vehicle.maxDamage = maxDamage;
            vehicle.damage = maxDamage;
            vehicle.fuelType = fuelType;
            vehicle.maxSpeed = maxSpeed;
            vehicle.acceleration = acceleration;
            vehicle.maxAcceleration = acceleration;
            vehicle.motorResMax = motorResMax;
        }
    }
}