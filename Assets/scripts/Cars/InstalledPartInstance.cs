using UnityEngine;

namespace Cars
{
    [System.Serializable]
    public class InstalledPartInstance
    {
        public PartData partData;
        public float currentDurability;

        public void Use(float amount)
        {
            currentDurability = Mathf.Max(0, currentDurability - amount);
        }

        public bool IsBroken => currentDurability <= 0;
    }
}