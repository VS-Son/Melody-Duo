using Gameplay;
using UI.Base;
using UI.Core;
using UI.State;
using UI.Widgets;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Screen_Root
{
    public class HomeScreen : UIScreen
    {
        [Header("Selected song (shared with Action Phase)")]
        [SerializeField] private SongInfoView songInfo;
        [Tooltip("Carousel side covers: previous and next song in the list.")]
        [SerializeField] private Image prevCover;
        [SerializeField] private Image nextCover;

        public override void Open()
        {
            base.Open();
            SongPrefs.SelectedChanged += RefreshCarousel;
            RefreshCarousel();
        }

        public override void Close()
        {
            SongPrefs.SelectedChanged -= RefreshCarousel;
            base.Close();
        }

        public void OnClickPlay()
        {
            // Remember the song on screen, so Action Phase and Gameplay use it even if the player never opened the list.
            if (songInfo != null && songInfo.Song != null) SongPrefs.Selected = songInfo.Song.id;
            UIStateMachine.ChangeState(UIScreenType.ActionPhaseScreen);
        }

        public void OnClickSongList() => UIStateMachine.ChangeState(UIScreenType.SongsScreen);

        public void OnClickPrevSong() => Step(-1);

        public void OnClickNextSong() => Step(1);

        public void OnClickDifficulty()
        {
            // TODO: open the difficulty dropdown.
        }

        private void Step(int step)
        {
            if (songInfo == null || songInfo.Config == null) return;
            var song = songInfo.Config.Neighbour(songInfo.Song, step);
            if (song != null) SongPrefs.Selected = song.id;
        }

        private void RefreshCarousel()
        {
            if (songInfo == null || songInfo.Config == null) return;
            songInfo.Refresh();
            var config = songInfo.Config;
            if (prevCover != null) prevCover.sprite = config.CoverFor(config.Neighbour(songInfo.Song, -1)) ?? prevCover.sprite;
            if (nextCover != null) nextCover.sprite = config.CoverFor(config.Neighbour(songInfo.Song, 1)) ?? nextCover.sprite;
        }
    }
}
