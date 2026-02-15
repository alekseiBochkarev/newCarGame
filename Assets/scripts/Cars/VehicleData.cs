using System.Collections.Generic;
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
    
    
    [CreateAssetMenu(menuName = "Vehicles/VehicleData")]
    public class VehicleData : ScriptableObject
    {
        public string id;
        public string displayName;
        public GameObject vehiclePrefab;
        public int price;
        public float maxBackSpeed;
        public float deacceleration;
        public FuelType defaultFuelType;
        public float masscar;
        
        // Категория ТС
        public VehicleCategory category;
        // список дефолтных запчастей
        public List<PartData> defaultParts;
    }
}