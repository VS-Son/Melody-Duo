using System.Collections.Generic;
using System.Text;
using Song.Config;
using Song.Loading;
using UnityEditor;
using UnityEngine;

// Not "...EditorTools.Song": a namespace segment named Song would hide the Song.* namespaces below it.
namespace MelodyDuo.EditorTools.SongTools
{
    /// <summary>
    /// Lists the songs the game cannot load: those with no download link in the sheet (meant to ship in the build)
    /// that are missing from SongEmbedded or miss their mp3 / chart there.
    /// </summary>
    public static class EmbeddedSongCheck
    {
        [MenuItem("Tools/Song/Check Embedded Songs")]
        private static void Check()
        {
            var config = FindAsset<SongConfig>();
            var embedded = FindAsset<SongEmbedded>();
            if (config == null || embedded == null)
            {
                Debug.LogError($"Embedded song check: SongConfig found {config != null}, SongEmbedded found {embedded != null}.");
                return;
            }

            var problems = new List<string>();
            var ok = 0;
            foreach (var song in config.rows)
            {
                if (song == null || song.disable) continue;
                if (SongFileLoader.IsLink(song.fileData) && SongFileLoader.IsLink(song.fileAudio)) continue;
                var entry = embedded.Find(song.id);
                if (entry == null) problems.Add($"{song.id}: not in SongEmbedded (sheet: chart '{song.fileData}', audio '{song.fileAudio}')");
                else if (entry.clip == null || entry.data == null)
                    problems.Add($"{song.id}: in SongEmbedded but missing {(entry.clip == null ? "the mp3" : "")}{(entry.clip == null && entry.data == null ? " and " : "")}{(entry.data == null ? "the chart" : "")}");
                else ok++;
            }

            var report = new StringBuilder($"Embedded song check: {ok} ready, {problems.Count} cannot be loaded.");
            foreach (var p in problems) report.Append("\n- ").Append(p);
            if (problems.Count == 0) Debug.Log(report, embedded);
            else Debug.LogWarning(report, embedded);
        }

        private static T FindAsset<T>() where T : Object
        {
            foreach (var guid in AssetDatabase.FindAssets("t:" + typeof(T).Name))
            {
                var asset = AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid));
                if (asset != null) return asset;
            }
            return null;
        }
    }
}
