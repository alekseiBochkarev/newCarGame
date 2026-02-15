using System.Collections.Generic;
using UnityEngine;

namespace Cars
{
    [CreateAssetMenu(fileName = "TrailerDatabase", menuName = "Trailers/Trailer Database")]
    public class TrailerDatabase : ScriptableObject
    {
        public List<TrailerEntry> trailers;
    }

    [System.Serializable]
    public class TrailerEntry
    {
        public int trailerNumber;
        public TrailerData data;
    }
}