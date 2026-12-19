using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MelodyDuo.Config
{
    /// <summary>
    /// A config table filled from one Google Sheet tab by Tools > Config > Update (Editor/Config/ConfigSync).
    /// Each sheet column fills the public field of the row type with the same name; other columns are ignored.
    /// The game only reads the asset, never the sheet.
    /// </summary>
    public abstract class SheetTable : ScriptableObject
    {
        [Header("Filled by Tools > Config > Update. Do not edit by hand: the next update overwrites it.")]
        [Tooltip("Hash of the last imported CSV; an update with the same data leaves the asset untouched.")]
        public string sourceHash;
        [Tooltip("When the data last changed (UTC, ISO 8601).")]
        public string updatedAt;

        /// <summary>Type of one row; its public fields are matched to the sheet columns by name.</summary>
        public abstract Type RowType { get; }

        /// <summary>Replace all rows (the list holds RowType objects).</summary>
        public abstract void SetRows(IList rows);

        /// <summary>Rows read from the sheet, before SetRows. Add a message for each problem; any error cancels the update.</summary>
        public virtual void Validate(IList rows, List<string> errors)
        {
        }
    }

    /// <summary>SheetTable with typed rows.</summary>
    public abstract class SheetTable<TRow> : SheetTable where TRow : class, new()
    {
        public List<TRow> rows = new();

        public override Type RowType => typeof(TRow);

        public override void SetRows(IList list)
        {
            rows = new List<TRow>(list.Count);
            foreach (var row in list) rows.Add((TRow)row);
        }

        public sealed override void Validate(IList list, List<string> errors)
        {
            var typed = new List<TRow>(list.Count);
            foreach (var row in list) typed.Add((TRow)row);
            Validate(typed, errors);
        }

        /// <summary>Row i is sheet line i + 2 (line 1 is the header).</summary>
        protected virtual void Validate(List<TRow> list, List<string> errors)
        {
        }
    }
}
