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
    }
}
