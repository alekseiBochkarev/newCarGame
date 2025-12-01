namespace Cars
{
    [System.Serializable]
    public class VehicleState
    {
        public string id;
        public float kilometers;
        public float fuel;
        public float maxFuel;
        public float damage;
        public float motorResCurrent;
        public float padsResCurrent;
        public float brakeForce;
        public float acceleration;
        public float xp;
        public FuelType fuelType;
        public float maxAcceleration;
        public float motorResMax;
        public float motorResCurr;
        public float kolodkiResMax;
        public float kolodkiResCurr;
        public float maxbrakeForce;
        public float maxdamage;
        public float carrying;
        public float maxSpeed;
    }
}