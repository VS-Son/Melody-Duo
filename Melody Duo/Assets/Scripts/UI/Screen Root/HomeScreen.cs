using UI.Base;
using UI.Core;
using UI.State;

namespace UI.Screen_Root
{
    public class HomeScreen : UIScreen
    {
        public void OnClickPlay() => UIStateMachine.ChangeState(UIScreenType.ActionPhaseScreen);

        public void OnClickSongList() => UIStateMachine.ChangeState(UIScreenType.SongsScreen);
    }
}
