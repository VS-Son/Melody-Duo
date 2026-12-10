using UI.Base;
using UI.Core;
using UI.State;

namespace UI.Common_Root
{

    public class NavBarCommon : UICommon
    {
        public void OnClickShop() => UIStateMachine.ChangeState(UIScreenType.ShopScreen);

        public void OnClickEvent() => UIStateMachine.ChangeState(UIScreenType.EventScreen);

        public void OnClickReward()
        {
        }

        public void OnClickRank() => UIStateMachine.ChangeState(UIScreenType.RankScreen);
    }
}
