using UI.Base;
using UI.Core;
using UI.State;

namespace UI.Screen_Root
{
    public class SongsScreen : UIScreen
    {
        public void OnClickPlaySong() => UIStateMachine.ChangeState(UIScreenType.ActionPhaseScreen);

        public void OnClickFavorite(int index)
        {
        }

        public void OnTabSelected(int index)
        {
        }
    }
}
