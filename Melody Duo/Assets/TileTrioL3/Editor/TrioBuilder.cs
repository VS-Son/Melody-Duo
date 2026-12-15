using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
using System.IO;

namespace TileTrioL3.Editor
{
    public static class TrioBuilder
    {
        const string Root = "Assets/TileTrioL3/";
        static readonly string[] Skins = { "Fire", "Ice", "BlackHole", "Galaxy" };

        [MenuItem("Tools/Tile Trio L3/Build prefabs")]
        public static void Build()
        {
            foreach(string skin in Skins)
                if(Directory.Exists(Root+skin)) BuildOne(skin);
        }

        [MenuItem("Tools/Tile Trio L3/Build Galaxy only")]
        public static void BuildGalaxy() { BuildOne("Galaxy"); }

        static void BuildOne(string skin)
        {
            string path = Root+skin+"/";
            string file = path+"Motion.json";
            if(!File.Exists(file)) throw new FileNotFoundException("Missing motion file",file);
            var data = JsonUtility.FromJson<TrioTilePlayer.Library>(File.ReadAllText(file));
            if(data==null || data.skin!=skin || data.sprites==null || data.tracks==null)
                throw new InvalidDataException("Unexpected Trio data in "+file);
            foreach(var art in data.sprites)
            {
                if(art.files==null || art.files.Length==0 || art.fps<=0 || art.boxes==null ||
                   art.boxes.Length!=art.files.Length*4)
                    throw new InvalidDataException("Invalid sprite list for "+art.name);
                art.images=new Sprite[art.files.Length];
                for(int j=0;j<art.files.Length;j++)
                {
                    string source=path+"Sprites/"+art.files[j];
                    art.images[j]=AssetDatabase.LoadAssetAtPath<Sprite>(source);
                    if(!art.images[j])throw new InvalidDataException("Check sprite import at "+source);
                }
            }
            foreach(var track in data.tracks)
            {
                if(track.group<0 || track.group>7 || track.index<0 || track.index>=data.sprites.Length ||
                   track.clock<0 || track.clock>7 || track.rate<=0 || track.keys==null ||
                   track.keys.Length<6 || track.keys.Length%6!=0)
                    throw new InvalidDataException("Invalid track in "+file);
                if(track.clock==5 && data.holdBurstVariants>0 &&
                   track.keys.Length!=6*(track.rate+1)*(1+data.holdBurstVariants))
                    throw new InvalidDataException("Check the burst timeline in "+file);
            }
            var go = new GameObject(skin+"_L3");
            try
            {
                go.AddComponent<SortingGroup>();
                go.AddComponent<TrioTilePlayer>().data=data;
                string dest=AssetDatabase.GenerateUniqueAssetPath(path+go.name+".prefab");
                var result=PrefabUtility.SaveAsPrefabAsset(go,dest);
                if(!result)throw new IOException("Failed to save "+dest);
                Debug.Log("Created "+dest+". Enable Preview Sequence before Play for a demo.",result);
            }
            finally { Object.DestroyImmediate(go); }
        }
    }
}
