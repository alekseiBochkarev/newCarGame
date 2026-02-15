using System.Collections.Generic;
using UnityEngine;

namespace Cars
{
    [System.Serializable]
    public class VehicleState
    {
        public string id;
        public float fuel;
        public float maxFuel;
        public float damage;
        public float maxDamage;
        public float acceleration;
        public float maxAcceleration;
        public float brakeForce;
        public float maxBrakeForce;
        public float motorResCurr;
        public float motorResMax;
        public float padsResCurr;
        public float padsResMax;
        public float carryingCapacity;
        public float maxSpeed;
        public float kilometers;
        public float xp;
        public FuelType fuelType;
        public float masscar;
        public bool isPurchased;

        public List<SavedPartData> installedParts;
    }

    [System.Serializable]
    public class SavedPartData
    {
        public string partId;
        public float currentDurability;
    }
}