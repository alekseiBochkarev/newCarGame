using System;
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

            if (state.installedParts != null)
            {
                foreach (var saved in state.installedParts)
                {
                    var partData = FindPartDataById(saved.partId);
                    if (partData != null)
                    {
                        var instance = new InstalledPartInstance
                        {
                            partData = partData,
                            currentDurability = saved.currentDurability
                        };

                        installedParts.Add(instance);
                        
                    }
                }
            }
        }
        
        private PartData FindPartDataById(string partId)
        {
            return PartResolver.FindPartById(partId);
        }
        

        public void InstallPart(PartData part)
        {
            // Удаляем старую часть того же типа
            var existing = installedParts.FirstOrDefault(p => p.partData.GetType() == part.GetType());
            if (existing != null)
            {
                installedParts.Remove(existing);
            }
            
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
        
        public bool HasPart(PartData part)
        {
            Debug.Log($"ПРОВЕРЯЕМ ЗАПЧАСТЬ {part.partName}");
            var result = installedParts.Any(p => p.partData.partName == part.partName);
            Debug.Log($"результат {result}");
            return result;
        }
    }
}