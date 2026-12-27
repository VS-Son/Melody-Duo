using System;
using EnhancedUI.EnhancedScroller;
using UnityEngine;

namespace UI.Widgets
{
    /// <summary>One shelf of the Customize note list: a few NoteSkinCells side by side (reused by EnhancedScroller).</summary>
    public sealed class NoteSkinRowView : EnhancedScrollerCellView
    {
        [Tooltip("Left to right.")]
        [SerializeField] private NoteSkinCell[] cells;
        [Tooltip("Line under the shelf; hidden on the last row.")]
        [SerializeField] private GameObject divider;

        /// <summary>Fills the row for its row index (set by the page when the row is created).</summary>
        public Action<NoteSkinRowView, int> Binder;

        public event Action<NoteSkinCell> PreviewClicked;
        public event Action<NoteSkinCell> ActionClicked;

        public int CellCount => cells.Length;

        /// <summary>Row index in the list (the scroller's dataIndex is only set after GetCellView returns).</summary>
        public int Row { get; private set; }

        public NoteSkinCell Cell(int slot) => cells[slot];

        public void Show(int row, bool last)
        {
            Row = row;
            if (divider != null) divider.SetActive(!last);
            Binder?.Invoke(this, row);
        }

        public override void RefreshCellView() => Binder?.Invoke(this, Row);

        // Persistent listeners of the cells' buttons (argument = slot in the row).
        public void OnClickPreview(int slot) => PreviewClicked?.Invoke(cells[slot]);

        public void OnClickAction(int slot) => ActionClicked?.Invoke(cells[slot]);
    }
}
