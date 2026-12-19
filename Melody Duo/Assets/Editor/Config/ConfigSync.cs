using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using MelodyDuo.Config;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

namespace MelodyDuo.EditorTools.Config
{
    /// <summary>
    /// Pulls config tables from Google Sheets into ScriptableObject assets:
    /// download the tab as CSV -> map columns to fields by name -> validate -> write the asset.
    /// Any error leaves the asset unchanged. Same data as last time = no write (no Git noise).
    /// Command line: Unity -batchmode -quit -projectPath "Melody Duo" -executeMethod MelodyDuo.EditorTools.Config.ConfigSync.UpdateAllBatch
    /// </summary>
    public static class ConfigSync
    {
        public const string SettingsPath = "Assets/Editor/Config/ConfigSyncSettings.asset";
        private const string MenuRoot = "Tools/Config/";
        private const int MaxErrorsShown = 30;

        private enum Result { Updated, Unchanged, Failed }

        [MenuItem(MenuRoot + "Update All", priority = 0)]
        private static void UpdateAllMenu() => RunAll(force: false, interactive: true);

        [MenuItem(MenuRoot + "Force Update All", priority = 1)]
        private static void ForceUpdateAllMenu() => RunAll(force: true, interactive: true);

        [MenuItem(MenuRoot + "Settings", priority = 20)]
        private static void SelectSettings()
        {
            Selection.activeObject = LoadSettings(create: true);
            EditorGUIUtility.PingObject(Selection.activeObject);
        }

        /// <summary>For -executeMethod: exits with code 1 if any table failed.</summary>
        public static void UpdateAllBatch()
        {
            var ok = RunAll(force: false, interactive: false);
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        /// <returns>False if any table failed.</returns>
        private static bool RunAll(bool force, bool interactive)
        {
            var settings = LoadSettings(create: interactive);
            if (settings == null)
            {
                Debug.LogError($"[ConfigSync] No settings at {SettingsPath}.");
                return false;
            }
            var summary = new StringBuilder();
            var failed = 0;
            try
            {
                var tables = settings.tables.Where(t => t.enabled).ToList();
                for (var i = 0; i < tables.Count; i++)
                {
                    var table = tables[i];
                    if (interactive) EditorUtility.DisplayProgressBar("Config", $"Updating {table.name}…", (float)i / tables.Count);
                    var result = Import(table, force, out var message);
                    if (result == Result.Failed) failed++;
                    summary.AppendLine($"{table.name}: {message}");
                }
            }
            finally
            {
                if (interactive) EditorUtility.ClearProgressBar();
            }
            AssetDatabase.SaveAssets();
            var text = summary.Length > 0 ? summary.ToString().TrimEnd() : "No enabled tables in the settings.";
            if (failed > 0) Debug.LogError("[ConfigSync] " + text);
            else Debug.Log("[ConfigSync] " + text);
            if (interactive)
                EditorUtility.DisplayDialog(failed > 0 ? "Config update: errors" : "Config update", text + (failed > 0 ? "\n\nDetails in the Console." : ""), "OK");
            return failed == 0;
        }

        private static Result Import(ConfigSyncSettings.Table table, bool force, out string message)
        {
            if (table.target == null) { message = "no target asset"; return Result.Failed; }
            var url = table.CsvUrl;
            if (url == null) { message = "Sheet Url has no sheet id"; return Result.Failed; }

            // 1. Download
            if (!Download(url, out var csv, out var error)) { message = error; return Result.Failed; }

            // 2. Parse and map columns to fields
            var errors = new List<string>();
            var rows = ReadRows(csv, table.target.RowType, errors, out var notes);
            foreach (var note in notes) Debug.LogWarning($"[ConfigSync] {table.name}: {note}", table.target);

            // 3. Validate (type errors from step 2, then the table's own rules)
            if (errors.Count == 0) table.target.Validate(rows, errors);
            if (errors.Count > 0)
            {
                var shown = string.Join("\n", errors.Take(MaxErrorsShown));
                var more = errors.Count > MaxErrorsShown ? $"\n… and {errors.Count - MaxErrorsShown} more" : "";
                Debug.LogError($"[ConfigSync] {table.name}: {errors.Count} error(s), asset NOT updated:\n{shown}{more}", table.target);
                message = $"{errors.Count} error(s), not updated";
                return Result.Failed;
            }

            // 4. Write only when the data changed
            var hash = Hash(csv);
            if (!force && hash == table.target.sourceHash)
            {
                message = $"{rows.Count} rows, no changes";
                return Result.Unchanged;
            }
            Undo.RecordObject(table.target, "Config update " + table.name);
            table.target.SetRows(rows);
            table.target.sourceHash = hash;
            table.target.updatedAt = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
            EditorUtility.SetDirty(table.target);
            AssetDatabase.SaveAssetIfDirty(table.target);
            message = $"{rows.Count} rows, updated";
            return Result.Updated;
        }

        private static bool Download(string url, out string text, out string error)
        {
            using var request = UnityWebRequest.Get(url);
            request.timeout = 30;
            var op = request.SendWebRequest();
            while (!op.isDone) System.Threading.Thread.Sleep(20);

            text = request.downloadHandler.text;
            if (request.result != UnityWebRequest.Result.Success)
            {
                error = $"download failed: {request.error}";
                return false;
            }
            // A private sheet answers with Google's sign-in page instead of CSV.
            var type = request.GetResponseHeader("Content-Type") ?? "";
            if (!type.StartsWith("text/csv", StringComparison.OrdinalIgnoreCase))
            {
                error = "not CSV (is the sheet shared as 'Anyone with the link can view'?)";
                return false;
            }
            error = null;
            return true;
        }

        /// <summary>CSV text -> list of row objects. Columns map to public fields by name (case ignored).</summary>
        private static IList ReadRows(string csv, Type rowType, List<string> errors, out List<string> notes)
        {
            notes = new List<string>();
            var list = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(rowType));
            var lines = CsvReader.Parse(csv);
            if (lines.Count == 0) { errors.Add("sheet is empty"); return list; }

            var fields = rowType.GetFields(BindingFlags.Public | BindingFlags.Instance)
                .ToDictionary(f => f.Name, f => f, StringComparer.OrdinalIgnoreCase);
            var header = lines[0];
            var columns = new FieldInfo[header.Length];
            var used = new HashSet<FieldInfo>();
            var unknown = new List<string>();
            for (var c = 0; c < header.Length; c++)
            {
                var name = header[c].Trim();
                if (name.Length == 0) continue;
                if (!fields.TryGetValue(name, out var field)) { unknown.Add(name); continue; }
                if (!used.Add(field)) { errors.Add($"column '{name}' appears twice"); continue; }
                columns[c] = field;
            }
            if (unknown.Count > 0) notes.Add("columns not in " + rowType.Name + " (ignored): " + string.Join(", ", unknown));
            var missing = fields.Values.Where(f => !used.Contains(f)).Select(f => f.Name).ToList();
            if (missing.Count > 0) notes.Add("fields with no column (left at default): " + string.Join(", ", missing));

            for (var r = 1; r < lines.Count; r++)
            {
                var cells = lines[r];
                if (cells.All(string.IsNullOrWhiteSpace)) continue; // blank line at the end of the sheet
                var row = Activator.CreateInstance(rowType);
                for (var c = 0; c < columns.Length && c < cells.Length; c++)
                {
                    var field = columns[c];
                    if (field == null) continue;
                    if (TryConvert(cells[c], field.FieldType, out var value, out var problem)) field.SetValue(row, value);
                    else errors.Add($"line {r + 1}, column '{field.Name}': {problem}");
                }
                list.Add(row);
            }
            return list;
        }

        /// <summary>Sheet text -> field value. Empty cells give the type's default; numbers use '.' as decimal point.</summary>
        private static bool TryConvert(string raw, Type type, out object value, out string problem)
        {
            var s = raw.Trim();
            problem = null;
            value = null;
            if (type == typeof(string)) { value = s; return true; }
            if (s.Length == 0)
            {
                value = type.IsValueType ? Activator.CreateInstance(type) : null;
                return true;
            }
            var inv = CultureInfo.InvariantCulture;
            if (type == typeof(int) && int.TryParse(s, NumberStyles.Integer, inv, out var i)) { value = i; return true; }
            if (type == typeof(long) && long.TryParse(s, NumberStyles.Integer, inv, out var l)) { value = l; return true; }
            if (type == typeof(float) && float.TryParse(s, NumberStyles.Float, inv, out var f)) { value = f; return true; }
            if (type == typeof(double) && double.TryParse(s, NumberStyles.Float, inv, out var d)) { value = d; return true; }
            if (type == typeof(bool))
            {
                switch (s.ToLowerInvariant())
                {
                    case "true": case "1": case "yes": case "x": value = true; return true;
                    case "false": case "0": case "no": value = false; return true;
                }
            }
            if (type.IsEnum)
            {
                foreach (var name in Enum.GetNames(type))
                    if (string.Equals(name, s, StringComparison.OrdinalIgnoreCase)) { value = Enum.Parse(type, name); return true; }
                problem = $"'{s}' is not one of {string.Join("/", Enum.GetNames(type))}";
                return false;
            }
            problem = $"'{s}' is not a valid {type.Name}";
            return false;
        }

        private static string Hash(string text)
        {
            using var sha = SHA1.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(text));
            return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
        }

        private static ConfigSyncSettings LoadSettings(bool create)
        {
            var settings = AssetDatabase.LoadAssetAtPath<ConfigSyncSettings>(SettingsPath);
            if (settings != null || !create) return settings;
            settings = ScriptableObject.CreateInstance<ConfigSyncSettings>();
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(SettingsPath));
            AssetDatabase.CreateAsset(settings, SettingsPath);
            return settings;
        }
    }
}
