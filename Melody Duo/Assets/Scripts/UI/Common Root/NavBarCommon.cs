using UI.Base;
using UI.Core;
using UI.State;

namespace UI.Common_Root
{

    public class NavBarCommon : UICommon
    {
        // Unity never calls constructors with arguments on a MonoBehaviour, so the type is fixed here.
        public override UICommonType UICommonType => UICommonType.NavBar;

        public void OnClickShop() => UIStateMachine.ChangeState(UIScreenType.ShopScreen);

        public void OnClickEvent() => UIStateMachine.ChangeState(UIScreenType.EventScreen);

        public void OnClickHome() => UIStateMachine.ChangeState(UIScreenType.HomeScreen);

        // No Customize screen yet (tile skins etc.); the tab only highlights for now.
        public void OnClickCustomize()
        {
        }

        public void OnClickRank() => UIStateMachine.ChangeState(UIScreenType.RankScreen);
    }
}
