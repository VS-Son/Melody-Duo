using System;
using System.Collections.Generic;
using UnityEngine;

namespace Song.Config
{
    [Serializable]
    public class SongEmbeddedData
    {
        public string id;
        public AudioClip clip;
        public TextAsset data;
    }
    [CreateAssetMenu(fileName = "SongEmbedded", menuName = "ScriptableObjects/SongConfig/SongEmbedded")]
    public class SongEmbedded : ScriptableObject
    {
       public List<SongEmbeddedData> listSongEmbedded = new();
       public SongEmbeddedData Find(string id)
       {
           if(string.IsNullOrEmpty(id)) return null;
           return listSongEmbedded.Find(x => x.id == id);
       }
    }
}
