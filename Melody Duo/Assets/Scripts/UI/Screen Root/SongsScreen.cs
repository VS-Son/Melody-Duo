using System.Collections.Generic;
using EnhancedUI.EnhancedScroller;
using Gameplay;
using MelodyDuo.Config;
using UI.Base;
using UI.Core;
using UI.State;
using UI.Widgets;
using UnityEngine;

namespace UI.Screen_Root
{
    /// <summary>
    /// Song list built from SongConfig (synced from Google Sheets: Tools > Config > Update All).
    /// EnhancedScroller only creates the rows that fit on screen and reuses them while scrolling,
    /// so the cost does not grow with the number of songs.
    /// </summary>
    public class SongsScreen : UIScreen, IEnhancedScrollerDelegate
    {
        private enum Tab { All, Hot, Favorite, Search }

        [SerializeField] private SongConfig songConfig;
        [SerializeField] private EnhancedScroller scroller;
        [SerializeField] private SongRowView rowPrefab;
        [Tooltip("Row height without the spacing (EnhancedScroller.spacing adds it).")]
        [SerializeField] private float rowHeight = 250f;

        private readonly List<SongData> _visible = new();
        private Tab _tab;

        private void Awake()
        {
            scroller.cellViewInstantiated += OnRowCreated;
        }

        public override void Open()
        {
            base.Open();
            SongPrefs.FavoritesChanged += OnFavoritesChanged;
            Refresh();
        }

        public override void Close()
        {
            SongPrefs.FavoritesChanged -= OnFavoritesChanged;
            base.Close();
        }

        public void OnTabSelected(int index)
        {
            _tab = (Tab)index;
            Refresh();
        }

        // IEnhancedScrollerDelegate

        public int GetNumberOfCells(EnhancedScroller s) => _visible.Count;

        public float GetCellViewSize(EnhancedScroller s, int dataIndex) => rowHeight;

        public EnhancedScrollerCellView GetCellView(EnhancedScroller s, int dataIndex, int cellIndex)
        {
            var row = (SongRowView)s.GetCellView(rowPrefab);
            var song = _visible[dataIndex];
            row.Show(song, songConfig.CoverFor(song), SongPrefs.IsFavorite(song.id));
            return row;
        }

        /// <param name="keepScroll">Stay at the same place in the list (else back to the top).</param>
        private void Refresh(bool keepScroll = false)
        {
            _visible.Clear();
            if (songConfig != null)
                foreach (var song in songConfig.rows)
                    if (SongConfig.IsListed(song) && MatchesTab(song)) _visible.Add(song);

            var position = keepScroll ? scroller.NormalizedScrollPosition : 0f;
            scroller.Delegate = this;
            scroller.ReloadData(position);
        }

        private bool MatchesTab(SongData song)
        {
            switch (_tab)
            {
                case Tab.Hot:
                    return song.label == "hot" || song.label == "superHot";
                case Tab.Favorite:
                    return SongPrefs.IsFavorite(song.id);
                default:
                    // TODO: Search tab: filter by text once the search field exists.
                    return true;
            }
        }

        private void OnRowCreated(EnhancedScroller s, EnhancedScrollerCellView cell)
        {
            var row = (SongRowView)cell;
            row.PlayClicked += OnRowPlay;
            row.FavoriteClicked += OnRowFavorite;
        }

        private void OnRowPlay(SongRowView row)
        {
            // TODO: unlock check (Ads / Currency) before playing.
            SongPrefs.Selected = row.Song.id;
            UIStateMachine.ChangeState(UIScreenType.ActionPhaseScreen);
        }

        private void OnRowFavorite(SongRowView row) =>
            SongPrefs.SetFavorite(row.Song.id, !SongPrefs.IsFavorite(row.Song.id));

        private void OnFavoritesChanged()
        {
            // The Favorite tab drops a song as soon as it is unfavourited; other tabs only update the hearts on screen.
            if (_tab == Tab.Favorite) Refresh(keepScroll: true);
            else scroller.RefreshActiveCellViews();
        }
    }
}
