using UI.Base;
using UI.Core;
using UI.State;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Common_Root
{
    public class TopBarCommon : UICommon
    {
         public Button back;
        [SerializeField] private Button coinCounter;
        [SerializeField] private Button setting;
        [SerializeField] private Button gem;
        [SerializeField] private Button gameplayHUD;



        public override UICommonType UICommonType => UICommonType.TopBar;

        public override void Refresh(UIScreen screen)
        {
            SetVisible(back, screen.back);
            SetVisible(coinCounter, screen.coin);
            SetVisible(gem, screen.gem);
            SetVisible(setting, screen.setting);
            SetVisible(gameplayHUD, screen.gameplayHUD);
        }

        public void OnClickBack() => UIStateMachine.BackState();

        private static void SetVisible(Component target, bool visible)
        {
            if (target != null) target.gameObject.SetActive(visible);
        }
    }
}
