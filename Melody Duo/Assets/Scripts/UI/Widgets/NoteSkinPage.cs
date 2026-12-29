using EnhancedUI.EnhancedScroller;
using Gameplay;
using TMPro;
using UI.Popup_Root;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Widgets
{
    /// <summary>
    /// The Note page of Customize: a shelf list of note skins (EnhancedScroller) and, in place of the lane preview,
    /// a stage showing one skin's pair of Small notes. Tapping a pair previews it on the stage;
    /// the button under it unlocks / selects the skin.
    /// </summary>
    public sealed class NoteSkinPage : MonoBehaviour, IEnhancedScrollerDelegate
    {
        [SerializeField] private NoteSkinConfig config;

        [Header("Stage (shown instead of the lane preview)")]
        [SerializeField] private GameObject preview;
        [SerializeField] private Image stageNotes;
        [SerializeField] private TextMeshProUGUI stageName;

        [Header("List")]
        [SerializeField] private EnhancedScroller scroller;
        [SerializeField] private NoteSkinRowView rowPrefab;
        [Tooltip("Row height without the spacing (EnhancedScroller.spacing adds it).")]
        [SerializeField] private float rowHeight = 322f;

        private string _previewId;
        private bool _listLoaded;

        private string EquippedId => config.Resolve(NoteSkinProgress.Selected)?.id;

        private void Awake() => scroller.cellViewInstantiated += OnRowCreated;

        private void OnEnable()
        {
            NoteSkinProgress.Changed += Refresh;
            PlayerWallet.Changed += Refresh;
            if (preview != null) preview.SetActive(true);
            _previewId = EquippedId;
            Refresh();
            LoadList();
        }

        private void OnDisable()
        {
            NoteSkinProgress.Changed -= Refresh;
            PlayerWallet.Changed -= Refresh;
            if (preview != null) preview.SetActive(false);
        }

        private void OnClickPreview(NoteSkinCell cell)
        {
            _previewId = cell.SkinId;
            Refresh();
        }

        private void OnClickAction(NoteSkinCell cell)
        {
            var entry = config.Find(cell.SkinId);
            if (entry == null) return;
            _previewId = entry.id;
            if (entry.id == EquippedId)
            {
                Refresh();
                return;
            }
            if (!NoteSkinProgress.IsUnlocked(entry))
            {
                switch (entry.unlock)
                {
                    case TileSkinUnlock.Coin:
                        Refresh();
                        CoinPurchase.Ask(entry.displayName, entry.unlockValue, () =>
                        {
                            if (!NoteSkinProgress.TryBuy(entry)) return;
                            NoteSkinProgress.Selected = entry.id;
                            Refresh();
                        });
                        return;
                    case TileSkinUnlock.Ad:
                        // Placeholder until an ad SDK exists: each tap counts as one watched ad.
                        // TODO: show a rewarded ad and count it only in its reward callback.
                        if (!NoteSkinProgress.AddWatchedAd(entry)) return;
                        break;
                    case TileSkinUnlock.Level:
                        // TODO: unlock (NoteSkinProgress.Unlock) when the player reaches level entry.unlockValue.
                        cell.Deny();
                        return;
                    default:
                        return;
                }
            }
            NoteSkinProgress.Selected = entry.id;
            Refresh();
        }

        // IEnhancedScrollerDelegate

        public int GetNumberOfCells(EnhancedScroller s) => (config.skins.Count + rowPrefab.CellCount - 1) / rowPrefab.CellCount;

        public float GetCellViewSize(EnhancedScroller s, int dataIndex) => rowHeight;

        public EnhancedScrollerCellView GetCellView(EnhancedScroller s, int dataIndex, int cellIndex)
        {
            var row = (NoteSkinRowView)s.GetCellView(rowPrefab);
            row.Show(dataIndex, dataIndex == GetNumberOfCells(s) - 1);
            return row;
        }

        private void OnRowCreated(EnhancedScroller s, EnhancedScrollerCellView view)
        {
            var row = (NoteSkinRowView)view;
            row.Binder = BindRow;
            row.PreviewClicked += OnClickPreview;
            row.ActionClicked += OnClickAction;
        }

        private void BindRow(NoteSkinRowView row, int rowIndex)
        {
            var equipped = EquippedId;
            for (var slot = 0; slot < row.CellCount; slot++)
            {
                var cell = row.Cell(slot);
                var i = rowIndex * row.CellCount + slot;
                var entry = i < config.skins.Count ? config.skins[i] : null;
                cell.gameObject.SetActive(entry != null);
                if (entry != null) cell.Show(entry, entry.id == equipped);
            }
        }

        // The scroller sets itself up in Awake: build the rows the first time the page is on screen.
        private void LoadList()
        {
            if (_listLoaded || !scroller.gameObject.activeInHierarchy) return;
            scroller.Delegate = this;
            scroller.ReloadData();
            _listLoaded = true;
        }

        private void Refresh()
        {
            var shown = config.Resolve(_previewId);
            if (stageNotes != null)
            {
                stageNotes.sprite = shown?.stage;
                stageNotes.enabled = stageNotes.sprite != null;
                if (stageNotes.sprite != null) stageNotes.SetNativeSize();
            }
            if (stageName != null) stageName.text = shown?.displayName ?? string.Empty;
            if (_listLoaded) scroller.RefreshActiveCellViews();
        }
    }
}
