using UI.Base;
using UI.Core;
using UI.State;

namespace UI.Screen_Root
{
    public class HomeScreen : UIScreen
    {
        public void OnClickPlay() => UIStateMachine.ChangeState(UIScreenType.ActionPhaseScreen);

        public void OnClickSongList() => UIStateMachine.ChangeState(UIScreenType.SongsScreen);

        public void OnClickPrevSong()
        {
            // TODO: rotate the song carousel to the previous song.
        }

        public void OnClickNextSong()
        {
            // TODO: rotate the song carousel to the next song.
        }

        public void OnClickDifficulty()
        {
            // TODO: open the difficulty dropdown.
        }
    }
}
