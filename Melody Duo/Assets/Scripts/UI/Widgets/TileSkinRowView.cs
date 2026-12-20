using System;
using EnhancedUI.EnhancedScroller;
using UnityEngine;

namespace UI.Widgets
{
    /// <summary>
    /// One shelf of the Customize tile list: a few TileSkinCells side by side.
    /// EnhancedScroller reuses rows while scrolling, so the screen fills the cells (Binder) every time a row shows other skins.
    /// </summary>
    public sealed class TileSkinRowView : EnhancedScrollerCellView
    {
        [Tooltip("Left to right.")]
        [SerializeField] private TileSkinCell[] cells;
        [Tooltip("Line under the shelf; hidden on the last row.")]
        [SerializeField] private GameObject divider;

        /// <summary>Fills the row for its data index (set by the screen when the row is created).</summary>
        public Action<TileSkinRowView, int> Binder;

        public event Action<TileSkinCell> SkinClicked;
        public event Action<TileSkinCell> UpgradeClicked;

        public int CellCount => cells.Length;

        /// <summary>Row index in the list (the scroller's dataIndex is only set after GetCellView returns).</summary>
        public int Row { get; private set; }

        public TileSkinCell Cell(int slot) => cells[slot];

        public void Show(int row, bool last)
        {
            Row = row;
            if (divider != null) divider.SetActive(!last);
            Binder?.Invoke(this, row);
        }

        public override void RefreshCellView() => Binder?.Invoke(this, Row);

        // Persistent listeners of the cells' buttons (argument = slot in the row).
        public void OnClickSkin(int slot) => SkinClicked?.Invoke(cells[slot]);

        public void OnClickUpgrade(int slot) => UpgradeClicked?.Invoke(cells[slot]);
    }
}
