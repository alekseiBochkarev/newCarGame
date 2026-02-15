using System.Collections.Generic;
using UnityEngine;

namespace Cars
{
    [CreateAssetMenu(menuName = "Trailers/TrailerData")]
    public class TrailerData: ScriptableObject
    {
        public string id;
        public string displayName;
        public GameObject trailerPrefab;
        public int price;
        
        public float mass;
        public float carryingCapacity;
        // Категория ТС
        public VehicleCategory category;
    }
}