using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Cars
{
    public class VehicleRuntime
    {
        public VehicleData vehicleData;
        public VehicleState state;
        public List<InstalledPartInstance> installedParts = new();

        public VehicleRuntime(VehicleData data, VehicleState loadedState = null)
        {
            vehicleData = data;
            state = loadedState ?? new VehicleState { id = data.id };
        }

        public void InstallPart(PartData part)
        {
            if (part is IAppliablePart appliable)
            {
                appliable.ApplyTo(state);
            }

            if (part.HasDurability)
            {
                installedParts.Add(new InstalledPartInstance
                {
                    partData = part,
                    currentDurability = GetMaxDurability(part)
                });
            }
        }

        private float GetMaxDurability(PartData part)
        {
            return part.MaxDurability;
        }

        public void ApplyInstalledParts()
        {
            foreach (var part in installedParts)
            {
                if (part.partData is IAppliablePart appliable)
                {
                    appliable.ApplyTo(state);
                }
            }
        }

        public VehicleState ToSaveData()
        {
            state.installedParts = installedParts.Select(p => new SavedPartData
            {
                partId = p.partData.name,
                currentDurability = p.currentDurability
            }).ToList();

            return state;
        }
        
        public InstalledPartInstance GetInstalledPart<T>() where T : PartData
        {
            return installedParts.FirstOrDefault(p => p.partData is T);
        }

        public T GetPartData<T>() where T : PartData
        {
            return installedParts
                .FirstOrDefault(p => p.partData is T)?
                .partData as T;
        }
    }
}