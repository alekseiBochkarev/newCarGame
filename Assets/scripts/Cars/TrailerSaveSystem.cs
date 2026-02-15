using System.IO;
using UnityEngine;

namespace Cars
{
    public static class TrailerSaveSystem
    {
        private static string GetPath(string trailerId)
        {
            return Path.Combine(Application.persistentDataPath, trailerId + "_trailer.json");
        }

        public static void SaveTrailerState(TrailerState state)
        {
            string json = JsonUtility.ToJson(state, true);
            File.WriteAllText(GetPath(state.id), json);
        }

        public static TrailerState LoadTrailerState(string trailerId)
        {
            string path = GetPath(trailerId);
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                return JsonUtility.FromJson<TrailerState>(json);
            }

            return null;
        }
    }
}