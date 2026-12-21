using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Tools;
using Tools.Config;
using UnityEngine;

namespace MelodyDuo.EditorTools.Config
{
    /// <summary>Which Google Sheet tab fills which config asset. Edit with Tools > Config > Settings.</summary>
    [CreateAssetMenu(fileName = "ConfigSyncSettings", menuName = "ScriptableObjects/ConfigSyncSettings")]
    public class ConfigSyncSettings : ScriptableObject
    {
        [Serializable]
        public class Table
        {
            [Tooltip("Name shown in logs.")]
            public string name;
            [Tooltip("Link of the sheet tab, copied from the browser (…/spreadsheets/d/<id>/edit?gid=<tab>). " +
                     "The sheet must be shared as 'Anyone with the link can view'.")]
            public string sheetUrl;
            [Tooltip("Asset the rows are written to.")]
            public SheetTable target;
            public bool enabled = true;

            private static readonly Regex IdPattern = new(@"/spreadsheets/d/([A-Za-z0-9_-]+)");
            private static readonly Regex GidPattern = new(@"[#&?]gid=(\d+)");

            /// <summary>CSV export link of the tab, or null when Sheet Url has no sheet id.</summary>
            public string CsvUrl
            {
                get
                {
                    var id = IdPattern.Match(sheetUrl ?? string.Empty);
                    if (!id.Success) return null;
                    var gid = GidPattern.Match(sheetUrl);
                    return $"https://docs.google.com/spreadsheets/d/{id.Groups[1].Value}/export?format=csv&gid={(gid.Success ? gid.Groups[1].Value : "0")}";
                }
            }
        }

        public List<Table> tables = new();
    }
}
