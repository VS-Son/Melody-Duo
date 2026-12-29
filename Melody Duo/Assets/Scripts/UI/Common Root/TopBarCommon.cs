using Gameplay;
using TMPro;
using UI.Base;
using UI.Core;
using UI.Screen_Root;
using UI.State;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Common_Root
{
    public class TopBarCommon : UICommon
    {
         public Button back;
         public Button home;
         [SerializeField] private Button avatar;
        [SerializeField] private Button coinCounter;
        [SerializeField] private Button setting;
        [SerializeField] private Button gem;
        [SerializeField] private GameObject gameplayHUD;
        [SerializeField] private TextMeshProUGUI coinAmount;



        public override UICommonType UICommonType => UICommonType.TopBar;

        private void OnEnable()
        {
            PlayerWallet.Changed += RefreshCoins;
            RefreshCoins();
        }

        private void OnDisable() => PlayerWallet.Changed -= RefreshCoins;

        private void RefreshCoins()
        {
            if (coinAmount != null) coinAmount.text = PlayerWallet.Coins.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
        }

        public override void Refresh(UIScreen screen)
        {
            SetVisible(back, screen.back);
            SetVisible(home, screen.home);
            SetVisible(avatar, screen.avatar);
            SetVisible(coinCounter, screen.coin);
            SetVisible(gem, screen.gem);
            SetVisible(setting, screen.setting);
            SetVisible(gameplayHUD, screen.gameplayHUD);
        }

        public void OnClickBack() => UIStateMachine.BackState();

        public void OnClickHome() => UIStateMachine.ChangeState(UIScreenType.HomeScreen);

        /// <summary>Pause button of the gameplay HUD.</summary>
        public void OnClickPause()
        {
            var screen = UIManager.GetScreen<GameplayScreen>();
            if (screen != null) screen.Pause();
        }

        // No profile screen yet.
        public void OnClickAvatar()
        {
        }

        private static void SetVisible(Component target, bool visible)
        {
            if (target != null) SetVisible(target.gameObject, visible);
        }

        private static void SetVisible(GameObject target, bool visible)
        {
            if (target != null && target.activeSelf != visible) target.SetActive(visible);
        }

        public void OnSetting()
        {
            UIStateMachine.ChangeState(UIScreenType.SettingsScreen);
        }
    }
}
