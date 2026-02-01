using UnityEngine;

namespace Cars
{
    //Колодки
    [CreateAssetMenu(menuName = "Parts/BrakePads")]
    public class BrakePadData : PartData, IAppliablePart
    {
        public float maxBrakeForce;
        public float kolodkiResMax;
        
        public override float MaxDurability => kolodkiResMax;
        public override bool HasDurability => true;

        public void ApplyTo(VehicleState vehicle)
        {
            vehicle.maxBrakeForce = maxBrakeForce;
            vehicle.brakeForce = maxBrakeForce;
        }
    }
}