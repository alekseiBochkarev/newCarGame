using UnityEngine;

namespace Cars
{
    public class VehicleDatabaseHolder : MonoBehaviour
    {
        public static VehicleDatabaseHolder Instance;

        public VehicleDatabase vehicleDatabase;
        public TrailerDatabase trailerDatabase;
        
        public SuspensionDatabase suspensionDatabase;
        public BrakePadDatabase brakePadDatabase;
        public EngineDatabase engineDatabase;
        public FuelTankDatabase fuelTankDatabase;


        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject); // Не уничтожать при смене сцены
            }
            else
            {
                Destroy(gameObject); // Удалить дубликат, если он уже есть
            }
        }
    }
}