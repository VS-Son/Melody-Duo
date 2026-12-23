using System.IO;
using UnityEngine;
using System.Globalization;
namespace Song.Loading
{
    /// <summary>
    /// Downloaded song files on the device (Application.persistentDataPath/Songs/&lt;id&gt;/),
    /// with the sheet revision they were downloaded at.
    /// </summary>
    public static class SongCache
    {
        // TODO (Bài 3):
        // public static string FolderFor(string songId)
        // public static bool TryRead(string songId, string fileName, int revision, out byte[] bytes)  // wrong revision = miss
        // public static void Write(string songId, string fileName, int revision, byte[] bytes)        // temp file, then rename
        // public static void Delete(string songId)
        private const string RevisionFile = "revision.txt";
        private const string TempSuffix = ".tmp";
        public static string Root => Path.Combine(Application.persistentDataPath, "Songs");
        public static string FolderFor(string songId) => Path.Combine(Root, songId);
        public static bool TryGet(string songId, string fileName, int revision, out string path)
        {
            path = Path.Combine(FolderFor(songId), fileName);
            return IsComplete(songId, revision) && File.Exists(path);
        }

        public static bool IsComplete(string songId, int revision)
        {
            var file = Path.Combine(FolderFor(songId), RevisionFile);
            return File.Exists(file)
                   && int.TryParse(File.ReadAllText(file).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var saved)
                   && saved == revision;
        }
        public static string Write(string songId, string fileName, byte[] bytes)
        {
            var folder = FolderFor(songId);
            Directory.CreateDirectory(folder);
            var path = Path.Combine(folder, fileName);
            var temp = path + TempSuffix;
            File.WriteAllBytes(temp, bytes);
            if (File.Exists(path)) File.Delete(path); // File.Move does not overwrite
            File.Move(temp, path);
            return path;
        }
        public static void MarkComplete(string songId, int revision) =>
            File.WriteAllText(Path.Combine(FolderFor(songId), RevisionFile), revision.ToString(CultureInfo.InvariantCulture));

        public static void Delete(string songId)
        {
            var folder = FolderFor(songId);
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }
    }
}
