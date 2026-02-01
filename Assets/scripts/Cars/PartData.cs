using System.Collections.Generic;
using UnityEngine;

namespace Cars
{
    public abstract class PartData : ScriptableObject
    {
        public string partName;
        public Sprite icon;
        public int price;
        public List<VehicleData> compatibleVehicles;

        public virtual bool HasDurability => false;
        public virtual float MaxDurability => 0f;
    }
}