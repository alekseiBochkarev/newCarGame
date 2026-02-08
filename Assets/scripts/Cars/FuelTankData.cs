using UnityEngine;

namespace Cars
{
    //Бак
    [CreateAssetMenu(menuName = "Parts/FuelTank")]
    public class FuelTankData : PartData, IAppliablePart
    {
        public float maxFuel;
        
        public override bool HasDurability => false;

        public void ApplyTo(VehicleState vehicle)
        {
            vehicle.maxFuel = maxFuel;
            vehicle.fuel = maxFuel;
        }
    }
}