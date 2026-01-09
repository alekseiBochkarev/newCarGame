using UnityEngine;

namespace Cars
{
    //Рессоры 
    [CreateAssetMenu(menuName = "Parts/Suspension")]
    public class SuspensionData : PartData, IAppliablePart
    {
        public float carrying;

        public void ApplyTo(VehicleState vehicle)
        {
            vehicle.carryingCapacity = carrying;
        }
    }
}